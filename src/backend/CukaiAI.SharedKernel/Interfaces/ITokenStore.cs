namespace CukaiAI.SharedKernel.Interfaces;

public interface ITokenStore
{
    Task StoreRefreshTokenAsync(Guid userId, string jti, TimeSpan expiry, CancellationToken ct = default);
    Task<bool> ValidateAndRevokeRefreshTokenAsync(Guid userId, string jti, CancellationToken ct = default);
    Task RevokeAllUserTokensAsync(Guid userId, CancellationToken ct = default);
}
