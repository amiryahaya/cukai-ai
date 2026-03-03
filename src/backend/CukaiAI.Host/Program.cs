using System.Threading.RateLimiting;
using CukaiAI.Host.Middleware;
using CukaiAI.Host.ProblemDetails;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure;
using CukaiAI.Modules.Chat;
using CukaiAI.Modules.Documents;
using CukaiAI.Modules.Identity;
using CukaiAI.Modules.PersonalTax;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Graceful shutdown — allow in-flight LLM requests to complete
builder.WebHost.UseShutdownTimeout(TimeSpan.FromSeconds(30));

// Forwarded headers — required behind nginx reverse proxy
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<CukaiAI.Host.ProblemDetails.GlobalExceptionHandler>();

// Domain modules
IdentityModule.AddModule(builder.Services, builder.Configuration);
DocumentsModule.AddModule(builder.Services, builder.Configuration);
PersonalTaxModule.AddModule(builder.Services, builder.Configuration);
ChatModule.AddModule(builder.Services, builder.Configuration);

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, ct) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/problem+json";
        var problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Type = "https://cukai.ai/errors/rate-limited",
            Title = "Rate Limited",
            Status = 429,
            Detail = "Too many requests. Please try again later.",
            Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}"
        };
        problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        problemDetails.Extensions["errorCode"] = "rate_limit.exceeded";
        await context.HttpContext.Response.WriteAsJsonAsync(problemDetails, ct);
    };
    options.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Forwarded headers must be first — before any middleware that reads client IP
app.UseForwardedHeaders();

// Security headers are handled by nginx in production (avoids duplication).
// In development, add minimal headers inline.
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        await next();
    });
}

// HSTS + HTTPS redirection (production only)
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseHttpsRedirection();

// Global exception handler — IExceptionHandler (RFC 7807 Problem Details)
app.UseExceptionHandler();

// Input sanitization (Sprint 9) — before model binding
app.UseMiddleware<InputSanitizationMiddleware>();

// Audit logging (Sprint 9) — after auth to capture userId
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<AuditLogMiddleware>();

// PDPA consent check (Sprint 9) — after auth, before controllers
app.UseMiddleware<ConsentCheckMiddleware>();

// Module endpoints (Minimal API — replacing controllers)
IdentityModule.MapEndpoints(app);
DocumentsModule.MapEndpoints(app);
PersonalTaxModule.MapEndpoints(app);
ChatModule.MapEndpoints(app);

app.MapGet("/health", async (IHealthCheckService healthService, CancellationToken ct) =>
{
    var status = await healthService.CheckHealthAsync(ct);
    var statusCode = status.Status == "Healthy" ? 200 : 503;
    return Results.Json(status, statusCode: statusCode);
});

app.Run();

public partial class Program { }
