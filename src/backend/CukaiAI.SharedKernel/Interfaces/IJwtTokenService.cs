using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

public record TokenPair(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public interface IJwtTokenService
{
    TokenPair GenerateTokens(User user);
    Guid? ValidateRefreshToken(string refreshToken);
}
