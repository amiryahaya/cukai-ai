using System.Security.Claims;
using CukaiAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace CukaiAI.Host.Middleware;

/// <summary>
/// Verifies authenticated users have given PDPA consent before accessing protected endpoints.
/// Caches consent status in Redis to avoid DB query on every request.
/// </summary>
public class ConsentCheckMiddleware
{
    private readonly RequestDelegate _next;
    private const string ConsentCachePrefix = "consent:";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(1);

    private static readonly string[] ExemptPrefixes =
    [
        "/api/consent",
        "/api/auth",
        "/health"
    ];

    public ConsentCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.ToString();

        if (ExemptPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            await _next(context);
            return;
        }

        // Check Redis cache first
        var redis = context.RequestServices.GetRequiredService<IConnectionMultiplexer>();
        var db = redis.GetDatabase();
        var cacheKey = $"{ConsentCachePrefix}{userId}";

        var cached = await db.StringGetAsync(cacheKey);
        if (cached.HasValue && cached == "1")
        {
            await _next(context);
            return;
        }

        // Cache miss — check database
        var dbContext = context.RequestServices.GetRequiredService<CukaiDbContext>();
        var hasConsent = await dbContext.PdpaConsents
            .AnyAsync(c =>
                c.UserId == userId &&
                c.DataCollectionConsent &&
                c.DataProcessingConsent &&
                c.DataStorageConsent);

        if (hasConsent)
        {
            await db.StringSetAsync(cacheKey, "1", CacheTtl);
            await _next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.ContentType = "application/problem+json";
        var problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Type = "https://cukai.ai/errors/forbidden",
            Title = "Forbidden",
            Status = 403,
            Detail = "PDPA consent required. You must provide PDPA consent before accessing this resource.",
            Instance = $"{context.Request.Method} {context.Request.Path}"
        };
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        problemDetails.Extensions["errorCode"] = "consent.required";
        problemDetails.Extensions["redirect"] = "/api/consent";
        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
