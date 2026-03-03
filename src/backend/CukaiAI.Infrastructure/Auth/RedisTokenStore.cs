using CukaiAI.SharedKernel.Interfaces;
using StackExchange.Redis;

namespace CukaiAI.Infrastructure.Auth;

public class RedisTokenStore : ITokenStore
{
    private readonly IConnectionMultiplexer _redis;
    private const string Prefix = "refresh:";

    public RedisTokenStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task StoreRefreshTokenAsync(Guid userId, string jti, TimeSpan expiry, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var key = $"{Prefix}{userId}:{jti}";
        await db.StringSetAsync(key, "1", expiry);
    }

    public async Task<bool> ValidateAndRevokeRefreshTokenAsync(Guid userId, string jti, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var key = $"{Prefix}{userId}:{jti}";
        return await db.KeyDeleteAsync(key);
    }

    public async Task RevokeAllUserTokensAsync(Guid userId, CancellationToken ct = default)
    {
        var server = _redis.GetServers()[0];
        var db = _redis.GetDatabase();
        var pattern = $"{Prefix}{userId}:*";

        await foreach (var key in server.KeysAsync(pattern: pattern))
        {
            await db.KeyDeleteAsync(key);
        }
    }
}
