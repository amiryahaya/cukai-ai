using System.Security.Claims;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Extensions;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;
using CukaiAI.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CukaiAI.Modules.Identity;

public record RefreshRequest(string RefreshToken);

public record ConsentRequest(
    bool DataCollectionConsent,
    bool DataProcessingConsent,
    bool DataStorageConsent);

public record ConsentResponse(
    Guid Id,
    bool DataCollectionConsent,
    bool DataProcessingConsent,
    bool DataStorageConsent,
    DateTime ConsentedAt);

public class IdentityModule : IModule
{
    public static IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<SubscriptionService>();
        services.AddScoped<FeatureGateService>();
        return services;
    }

    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        MapAuthEndpoints(endpoints);
        MapUserEndpoints(endpoints);
        MapConsentEndpoints(endpoints);
        MapSubscriptionEndpoints(endpoints);
        return endpoints;
    }

    // ──────────────────────────────────────────────────────────────
    //  Auth endpoints
    // ──────────────────────────────────────────────────────────────
    private static void MapAuthEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth")
            .WithTags("Auth")
            .RequireRateLimiting("auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            AuthService authService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await authService.RegisterAsync(request, ct);
            return result.IsSuccess
                ? Results.Created("", result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapPost("/login", async (
            LoginRequest request,
            AuthService authService,
            ITokenStore tokenStore,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await authService.LoginAsync(request, ct);
            if (result.IsFailure)
                return result.Error.ToProblemDetailsResult(httpContext);

            // Store refresh token JTI for rotation tracking
            var tokenResponse = result.Value;
            var jti = authService.ExtractJti(tokenResponse.RefreshToken);
            if (jti is not null)
                await tokenStore.StoreRefreshTokenAsync(Guid.Parse(jti.Split(':')[0]), jti, TimeSpan.FromDays(7), ct);

            return Results.Ok(tokenResponse);
        });

        group.MapPost("/refresh", async (
            RefreshRequest request,
            AuthService authService,
            ITokenStore tokenStore,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            // Validate old refresh token JTI is still valid (not reused)
            var oldJti = authService.ExtractJti(request.RefreshToken);
            if (oldJti is not null)
            {
                var claims = authService.ExtractRefreshClaims(request.RefreshToken);
                if (claims is not null)
                {
                    var userIdClaim = claims.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (Guid.TryParse(userIdClaim, out var uid))
                    {
                        var isValid = await tokenStore.ValidateAndRevokeRefreshTokenAsync(uid, oldJti, ct);
                        if (!isValid)
                            return DomainErrors.Auth.RefreshTokenRevoked().ToProblemDetailsResult(httpContext);
                    }
                }
            }

            var result = await authService.RefreshAsync(request.RefreshToken, ct);
            if (result.IsFailure)
                return result.Error.ToProblemDetailsResult(httpContext);

            // Store new refresh token JTI
            var newJti = authService.ExtractJti(result.Value.RefreshToken);
            if (newJti is not null)
            {
                var newClaims = authService.ExtractRefreshClaims(result.Value.RefreshToken);
                var newUserId = newClaims?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (Guid.TryParse(newUserId, out var newUid))
                    await tokenStore.StoreRefreshTokenAsync(newUid, newJti, TimeSpan.FromDays(7), ct);
            }

            return Results.Ok(result.Value);
        });

        // Logout — revoke all refresh tokens
        group.MapPost("/logout", async (
            ClaimsPrincipal user,
            ITokenStore tokenStore,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            await tokenStore.RevokeAllUserTokensAsync(userIdResult.Value, ct);
            return Results.NoContent();
        }).RequireAuthorization();
    }

    // ──────────────────────────────────────────────────────────────
    //  User endpoints
    // ──────────────────────────────────────────────────────────────
    private static void MapUserEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        group.MapGet("/me", async (
            ClaimsPrincipal user,
            UserService userService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var result = await userService.GetCurrentUserAsync(userIdResult.Value, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapPut("/profile", async (
            UpdateProfileRequest request,
            ClaimsPrincipal user,
            UserService userService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var result = await userService.UpdateProfileAsync(userIdResult.Value, request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapPut("/language", async (
            UpdateLanguageRequest request,
            ClaimsPrincipal user,
            UserService userService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            if (!Enum.TryParse<Language>(request.Language, ignoreCase: true, out var language))
                return DomainErrors.User.InvalidLanguage().ToProblemDetailsResult(httpContext);

            var result = await userService.UpdateLanguageAsync(userIdResult.Value, language, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        // Data export — PDPA right of access
        group.MapGet("/me/data-export", async (
            ClaimsPrincipal user,
            UserService userService,
            CukaiDbContext dbContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var userId = userIdResult.Value;
            var userData = await userService.GetCurrentUserAsync(userId, ct);
            var consents = await dbContext.PdpaConsents
                .Where(c => c.UserId == userId)
                .Select(c => new { c.Id, c.DataCollectionConsent, c.DataProcessingConsent, c.DataStorageConsent, c.ConsentedAt })
                .ToListAsync(ct);

            return Results.Ok(new
            {
                user = userData.IsSuccess ? userData.Value : null,
                consents
            });
        });

        // Account deletion — PDPA right of erasure
        group.MapDelete("/me", async (
            ClaimsPrincipal user,
            CukaiDbContext dbContext,
            ITokenStore tokenStore,
            IConnectionMultiplexer redis,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var userId = userIdResult.Value;

            // Cascade delete: consents, documents, subscriptions, user
            var consents = await dbContext.PdpaConsents.Where(c => c.UserId == userId).ToListAsync(ct);
            dbContext.PdpaConsents.RemoveRange(consents);

            var documents = await dbContext.Documents.Where(d => d.UserId == userId).ToListAsync(ct);
            dbContext.Documents.RemoveRange(documents);

            var subscriptions = await dbContext.Subscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
            dbContext.Subscriptions.RemoveRange(subscriptions);

            var userEntity = await dbContext.Users.FindAsync([userId], ct);
            if (userEntity is not null)
                dbContext.Users.Remove(userEntity);

            await dbContext.SaveChangesAsync(ct);

            // Revoke tokens and clear consent cache
            await tokenStore.RevokeAllUserTokensAsync(userId, ct);
            var db = redis.GetDatabase();
            await db.KeyDeleteAsync($"consent:{userId}");

            return Results.NoContent();
        });
    }

    // ──────────────────────────────────────────────────────────────
    //  Consent endpoints
    // ──────────────────────────────────────────────────────────────
    private static void MapConsentEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/consent")
            .WithTags("Consent")
            .RequireAuthorization();

        group.MapPost("/", async (
            ConsentRequest request,
            ClaimsPrincipal user,
            CukaiDbContext dbContext,
            IConnectionMultiplexer redis,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (!request.DataCollectionConsent || !request.DataProcessingConsent || !request.DataStorageConsent)
                return DomainErrors.Consent.AllCategoriesMandatory().ToProblemDetailsResult(httpContext);

            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var consent = new PdpaConsent
            {
                Id = Guid.NewGuid(),
                UserId = userIdResult.Value,
                DataCollectionConsent = request.DataCollectionConsent,
                DataProcessingConsent = request.DataProcessingConsent,
                DataStorageConsent = request.DataStorageConsent,
                ConsentedAt = DateTime.UtcNow,
                IpAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            dbContext.PdpaConsents.Add(consent);
            await dbContext.SaveChangesAsync(ct);

            // Update consent cache
            var db = redis.GetDatabase();
            await db.StringSetAsync($"consent:{userIdResult.Value}", "1", TimeSpan.FromHours(1));

            return Results.Created("/api/consent", new ConsentResponse(
                consent.Id,
                consent.DataCollectionConsent,
                consent.DataProcessingConsent,
                consent.DataStorageConsent,
                consent.ConsentedAt));
        });

        group.MapGet("/", async (
            ClaimsPrincipal user,
            CukaiDbContext dbContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var consent = await dbContext.PdpaConsents
                .Where(c => c.UserId == userIdResult.Value)
                .OrderByDescending(c => c.ConsentedAt)
                .FirstOrDefaultAsync(ct);

            if (consent is null)
            {
                return Results.Ok(new
                {
                    hasConsent = false,
                    message = "PDPA consent has not been given yet."
                });
            }

            var hasAllConsents = consent.DataCollectionConsent
                && consent.DataProcessingConsent
                && consent.DataStorageConsent;

            return Results.Ok(new
            {
                hasConsent = hasAllConsents,
                consent = new ConsentResponse(
                    consent.Id,
                    consent.DataCollectionConsent,
                    consent.DataProcessingConsent,
                    consent.DataStorageConsent,
                    consent.ConsentedAt)
            });
        });

        // Consent withdrawal — PDPA Section 38
        group.MapPost("/withdraw", async (
            ClaimsPrincipal user,
            CukaiDbContext dbContext,
            IConnectionMultiplexer redis,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var withdrawal = new PdpaConsent
            {
                Id = Guid.NewGuid(),
                UserId = userIdResult.Value,
                DataCollectionConsent = false,
                DataProcessingConsent = false,
                DataStorageConsent = false,
                ConsentedAt = DateTime.UtcNow,
                IpAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            dbContext.PdpaConsents.Add(withdrawal);
            await dbContext.SaveChangesAsync(ct);

            // Clear consent cache
            var db = redis.GetDatabase();
            await db.KeyDeleteAsync($"consent:{userIdResult.Value}");

            return Results.Ok(new { message = "Consent withdrawn successfully." });
        });
    }

    // ──────────────────────────────────────────────────────────────
    //  Subscription endpoints
    // ──────────────────────────────────────────────────────────────
    private static void MapSubscriptionEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/subscription")
            .WithTags("Subscription")
            .RequireAuthorization();

        group.MapGet("/", async (
            ClaimsPrincipal user,
            SubscriptionService subscriptionService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var result = await subscriptionService.GetSubscriptionAsync(userIdResult.Value, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapPost("/upgrade", async (
            UpgradeRequest request,
            ClaimsPrincipal user,
            SubscriptionService subscriptionService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            if (!Enum.TryParse<SubscriptionTier>(request.Tier, ignoreCase: true, out var tier))
                return DomainErrors.Subscription.InvalidTier(request.Tier).ToProblemDetailsResult(httpContext);

            var result = await subscriptionService.UpgradeAsync(userIdResult.Value, tier, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapPost("/downgrade", async (
            ClaimsPrincipal user,
            SubscriptionService subscriptionService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var result = await subscriptionService.DowngradeAsync(userIdResult.Value, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });

        group.MapGet("/usage", async (
            ClaimsPrincipal user,
            SubscriptionService subscriptionService,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(httpContext);

            var result = await subscriptionService.GetUsageSummaryAsync(userIdResult.Value, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.Error.ToProblemDetailsResult(httpContext);
        });
    }
}
