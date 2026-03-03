using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;
using StackExchange.Redis;

namespace CukaiAI.Modules.Identity.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConnectionMultiplexer _redis;

    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IConnectionMultiplexer redis)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _redis = redis;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return DomainErrors.Auth.EmailRequired();

        if (string.IsNullOrWhiteSpace(request.Password))
            return DomainErrors.Auth.PasswordRequired();

        if (!new EmailAddressAttribute().IsValid(request.Email))
            return DomainErrors.Auth.InvalidEmailFormat();

        var passwordError = ValidatePassword(request.Password);
        if (passwordError is not null)
            return passwordError;

        if (await _userRepository.ExistsAsync(request.Email, ct))
            return DomainErrors.Auth.EmailAlreadyExists();

        if (!Enum.TryParse<Language>(request.Language, ignoreCase: true, out var language))
            language = Language.EN;

        var user = new User
        {
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            FullName = request.FullName?.Trim(),
            PreferredLanguage = language,
            IsActive = true,
            Subscription = new Subscription
            {
                Tier = SubscriptionTier.Free,
                StartDate = DateTime.UtcNow
            }
        };

        user = await _userRepository.CreateAsync(user, ct);

        var tokens = _jwtTokenService.GenerateTokens(user);

        return new AuthResponse(
            AccessToken: tokens.AccessToken,
            RefreshToken: tokens.RefreshToken,
            ExpiresAt: tokens.ExpiresAt,
            User: MapToDto(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return DomainErrors.Auth.EmailRequired();

        if (string.IsNullOrWhiteSpace(request.Password))
            return DomainErrors.Auth.PasswordRequired();

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        // Check account lockout
        var db = _redis.GetDatabase();
        var lockoutKey = $"lockout:{normalizedEmail}";
        var failedKey = $"login_failures:{normalizedEmail}";

        if (await db.KeyExistsAsync(lockoutKey))
            return DomainErrors.Auth.AccountLocked();

        var user = await _userRepository.GetByEmailAsync(normalizedEmail, ct);

        if (user is null || !user.IsActive)
            return DomainErrors.Auth.InvalidCredentials();

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            var failures = await db.StringIncrementAsync(failedKey);
            await db.KeyExpireAsync(failedKey, LockoutDuration);

            if (failures >= MaxFailedAttempts)
            {
                await db.StringSetAsync(lockoutKey, "1", LockoutDuration);
                await db.KeyDeleteAsync(failedKey);
                return DomainErrors.Auth.AccountLocked();
            }

            return DomainErrors.Auth.InvalidCredentials();
        }

        // Clear failed attempts on successful login
        await db.KeyDeleteAsync(failedKey);

        var tokens = _jwtTokenService.GenerateTokens(user);

        return new AuthResponse(
            AccessToken: tokens.AccessToken,
            RefreshToken: tokens.RefreshToken,
            ExpiresAt: tokens.ExpiresAt,
            User: MapToDto(user));
    }

    public async Task<Result<AuthResponse>> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var userId = _jwtTokenService.ValidateRefreshToken(refreshToken);

        if (userId is null)
            return DomainErrors.Auth.InvalidRefreshToken();

        var user = await _userRepository.GetByIdAsync(userId.Value, ct);

        if (user is null || !user.IsActive)
            return DomainErrors.Auth.UserInactive();

        var tokens = _jwtTokenService.GenerateTokens(user);

        return new AuthResponse(
            AccessToken: tokens.AccessToken,
            RefreshToken: tokens.RefreshToken,
            ExpiresAt: tokens.ExpiresAt,
            User: MapToDto(user));
    }

    /// <summary>
    /// Extracts the JTI claim from a refresh token without full validation.
    /// Returns null if the token cannot be read.
    /// </summary>
    public string? ExtractJti(string refreshToken)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(refreshToken))
                return null;

            var jwt = handler.ReadJwtToken(refreshToken);
            return jwt.Id; // JTI claim
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Extracts claims from a refresh token without full validation.
    /// Returns null if the token cannot be read.
    /// </summary>
    public ClaimsPrincipal? ExtractRefreshClaims(string refreshToken)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(refreshToken))
                return null;

            var jwt = handler.ReadJwtToken(refreshToken);
            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return null;
        }
    }

    private static Error? ValidatePassword(string password)
    {
        if (password.Length < 8)
            return DomainErrors.Auth.PasswordTooShort();

        if (!password.Any(char.IsUpper))
            return DomainErrors.Auth.PasswordNoUppercase();

        if (!password.Any(char.IsDigit))
            return DomainErrors.Auth.PasswordNoDigit();

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return DomainErrors.Auth.PasswordNoSpecialChar();

        return null;
    }

    private static UserDto MapToDto(User user) =>
        new(
            Id: user.Id,
            Email: user.Email,
            FullName: user.FullName,
            Language: user.PreferredLanguage.ToString());
}
