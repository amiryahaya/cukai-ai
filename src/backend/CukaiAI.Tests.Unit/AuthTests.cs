using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using StackExchange.Redis;

namespace CukaiAI.Tests.Unit;

public class AuthTests
{
    private static IConfiguration CreateJwtConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "CukaiAI-Test-Secret-Key-Min-32-Characters-Long!",
                ["Jwt:Issuer"] = "CukaiAI-Test",
                ["Jwt:Audience"] = "CukaiAI-Test-Users"
            })
            .Build();

    private static IConnectionMultiplexer CreateMockRedis()
    {
        var redis = Substitute.For<IConnectionMultiplexer>();
        var db = Substitute.For<IDatabase>();
        redis.GetDatabase(Arg.Any<int>(), Arg.Any<object>()).Returns(db);
        db.KeyExistsAsync(Arg.Any<RedisKey>(), Arg.Any<CommandFlags>()).Returns(false);
        db.StringIncrementAsync(Arg.Any<RedisKey>(), Arg.Any<long>(), Arg.Any<CommandFlags>()).Returns(1);
        db.KeyDeleteAsync(Arg.Any<RedisKey>(), Arg.Any<CommandFlags>()).Returns(true);
        db.KeyExpireAsync(Arg.Any<RedisKey>(), Arg.Any<TimeSpan?>(), Arg.Any<ExpireWhen>(), Arg.Any<CommandFlags>()).Returns(true);
        return redis;
    }

    private static AuthService CreateAuthService(
        IUserRepository? repo = null,
        IPasswordHasher? hasher = null,
        IJwtTokenService? jwt = null,
        IConnectionMultiplexer? redis = null)
    {
        return new AuthService(
            repo ?? Substitute.For<IUserRepository>(),
            hasher ?? Substitute.For<IPasswordHasher>(),
            jwt ?? Substitute.For<IJwtTokenService>(),
            redis ?? CreateMockRedis());
    }

    // 1. User creation has correct defaults
    [Fact]
    public void UserCreation_HasCorrectDefaults()
    {
        var user = new User { Email = "test@example.com", PasswordHash = "hash" };

        Assert.Equal(Language.EN, user.PreferredLanguage);
        Assert.True(user.IsActive);
        Assert.Empty(user.Documents);
        Assert.Null(user.TaxProfile);
        Assert.Null(user.Subscription);
    }

    // 2. Email validation rejects invalid format
    [Theory]
    [InlineData("not-an-email")]
    [InlineData("")]
    [InlineData("@missing-local.com")]
    public async Task Register_RejectsInvalidEmail(string email)
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest(email, "Password123!", null));

        Assert.True(result.IsFailure);
        Assert.Contains("auth.", result.Error.Code);
    }

    // 3. BCrypt hash produces unique outputs for same password
    [Fact]
    public void BCrypt_ProducesUniqueHashes()
    {
        var hasher = new BCryptPasswordHasher();
        var hash1 = hasher.Hash("Password123!");
        var hash2 = hasher.Hash("Password123!");

        Assert.NotEqual(hash1, hash2);
    }

    // 4. BCrypt verify succeeds with correct password
    [Fact]
    public void BCrypt_VerifiesCorrectPassword()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("Password123!");

        Assert.True(hasher.Verify("Password123!", hash));
        Assert.False(hasher.Verify("wrong-password", hash));
    }

    // 5. JWT contains correct claims
    [Fact]
    public void JWT_ContainsCorrectClaims()
    {
        var config = CreateJwtConfig();
        var jwtService = new JwtTokenService(config);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            FullName = "Test User",
            PreferredLanguage = Language.BM
        };

        var tokens = jwtService.GenerateTokens(user);

        Assert.NotEmpty(tokens.AccessToken);
        Assert.NotEmpty(tokens.RefreshToken);
        Assert.True(tokens.ExpiresAt > DateTime.UtcNow);

        // Validate refresh token returns correct user
        var userId = jwtService.ValidateRefreshToken(tokens.RefreshToken);
        Assert.Equal(user.Id, userId);
    }

    // 6. JWT access token expires
    [Fact]
    public void JWT_AccessTokenHasExpiry()
    {
        var config = CreateJwtConfig();
        var jwtService = new JwtTokenService(config);

        var user = new User { Id = Guid.NewGuid(), Email = "test@example.com" };
        var tokens = jwtService.GenerateTokens(user);

        // Expires within 16 minutes (15 min + small buffer)
        Assert.True(tokens.ExpiresAt < DateTime.UtcNow.AddMinutes(16));
        Assert.True(tokens.ExpiresAt > DateTime.UtcNow.AddMinutes(14));
    }

    // 7. Duplicate email registration returns conflict
    [Fact]
    public async Task Register_ReturnsConflictOnDuplicateEmail()
    {
        var repo = Substitute.For<IUserRepository>();
        repo.ExistsAsync("test@example.com", Arg.Any<CancellationToken>()).Returns(true);

        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest("test@example.com", "Password123!", null));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.email_exists", result.Error.Code);
    }

    // 8. TaxProfile validation
    [Fact]
    public void TaxProfile_DefaultValues()
    {
        var profile = new TaxProfile
        {
            UserId = Guid.NewGuid(),
            AssessmentYear = 2025
        };

        Assert.Equal(AssessmentType.SelfAssessment, profile.AssessmentType);
        Assert.True(profile.IsResident);
        Assert.False(profile.HasBusinessIncome);
        Assert.Null(profile.TinNumber);
    }

    // 9. Subscription isActive check
    [Fact]
    public void Subscription_IsActive_WhenNoEndDate()
    {
        var sub = new Subscription
        {
            Tier = SubscriptionTier.Basic,
            StartDate = DateTime.UtcNow.AddDays(-30),
            EndDate = null
        };
        Assert.True(sub.IsActive);
    }

    // 10. Subscription limits by tier
    [Fact]
    public void Subscription_IsInactive_WhenExpired()
    {
        var sub = new Subscription
        {
            Tier = SubscriptionTier.Basic,
            StartDate = DateTime.UtcNow.AddDays(-60),
            EndDate = DateTime.UtcNow.AddDays(-1)
        };
        Assert.False(sub.IsActive);
    }

    // ======================================================================
    // Password Validation Tests (Batch 1 — 1.5)
    // ======================================================================

    // 11. Empty password rejected
    [Fact]
    public async Task Register_RejectsEmptyPassword()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest("test@example.com", "", null));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.password_required", result.Error.Code);
    }

    // 12. Short password rejected (< 8 chars)
    [Fact]
    public async Task Register_RejectsShortPassword()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest("test@example.com", "Pass1!", null));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.password_too_short", result.Error.Code);
    }

    // 13. Password without uppercase rejected
    [Fact]
    public async Task Register_RejectsNoUppercase()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest("test@example.com", "password123!", null));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.password_no_uppercase", result.Error.Code);
    }

    // 14. Password without digit rejected
    [Fact]
    public async Task Register_RejectsNoDigit()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.RegisterAsync(new RegisterRequest("test@example.com", "PasswordOnly!", null));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.password_no_digit", result.Error.Code);
    }

    // 15. Login rejects empty email
    [Fact]
    public async Task Login_RejectsEmptyEmail()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.LoginAsync(new LoginRequest("", "Password123!"));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.email_required", result.Error.Code);
    }

    // 16. Login rejects empty password
    [Fact]
    public async Task Login_RejectsEmptyPassword()
    {
        var repo = Substitute.For<IUserRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var jwt = Substitute.For<IJwtTokenService>();
        var service = CreateAuthService(repo, hasher, jwt);

        var result = await service.LoginAsync(new LoginRequest("test@example.com", ""));

        Assert.True(result.IsFailure);
        Assert.Equal("auth.password_required", result.Error.Code);
    }
}
