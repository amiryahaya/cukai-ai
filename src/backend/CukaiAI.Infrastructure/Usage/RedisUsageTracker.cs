using CukaiAI.SharedKernel.Interfaces;
using StackExchange.Redis;

namespace CukaiAI.Infrastructure.Usage;

/// <summary>
/// Redis-backed usage tracker for per-user subscription counters.
/// Uses IConnectionMultiplexer for atomic INCR operations.
///
/// Key patterns:
///   Documents: usage:{userId}:documents:{yyyy-MM}        TTL: 31 days
///   Queries:   usage:{userId}:queries:{yyyy-MM-dd}        TTL: 24 hours
///   Forms:     usage:{userId}:forms:{season}               TTL: 6 months
///
/// Season is determined by the current tax season (e.g., "2025-season").
/// TTL is set only on first increment (INCR returns 1) to avoid resetting expiry.
/// </summary>
public class RedisUsageTracker : IUsageTracker
{
    private readonly IConnectionMultiplexer _redis;

    public RedisUsageTracker(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<int> IncrementDocumentUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetDocumentKey(userId);
        return await IncrementAsync(key, TimeSpan.FromDays(31));
    }

    public async Task<int> IncrementQueryUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetQueryKey(userId);
        return await IncrementAsync(key, TimeSpan.FromHours(24));
    }

    public async Task<int> IncrementFormUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetFormKey(userId);
        return await IncrementAsync(key, TimeSpan.FromDays(180));
    }

    public async Task<int> GetDocumentUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetDocumentKey(userId);
        return await GetCountAsync(key);
    }

    public async Task<int> GetQueryUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetQueryKey(userId);
        return await GetCountAsync(key);
    }

    public async Task<int> GetFormUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var key = GetFormKey(userId);
        return await GetCountAsync(key);
    }

    private static string GetDocumentKey(Guid userId) =>
        $"usage:{userId}:documents:{DateTime.UtcNow:yyyy-MM}";

    private static string GetQueryKey(Guid userId) =>
        $"usage:{userId}:queries:{DateTime.UtcNow:yyyy-MM-dd}";

    private static string GetFormKey(Guid userId) =>
        $"usage:{userId}:forms:{GetCurrentSeason()}";

    /// <summary>
    /// Gets the current tax season identifier.
    /// Tax season runs roughly Jan-Jun for the previous assessment year.
    /// We use year-based seasons for simplicity.
    /// </summary>
    private static string GetCurrentSeason()
    {
        var now = DateTime.UtcNow;
        return $"{now.Year}-season";
    }

    private async Task<int> IncrementAsync(string key, TimeSpan ttl)
    {
        var db = _redis.GetDatabase();
        var newCount = await db.StringIncrementAsync(key);

        // Set TTL only on first increment to avoid resetting expiry
        if (newCount == 1)
        {
            await db.KeyExpireAsync(key, ttl);
        }

        return (int)newCount;
    }

    private async Task<int> GetCountAsync(string key)
    {
        var db = _redis.GetDatabase();
        var value = await db.StringGetAsync(key);

        if (value.IsNullOrEmpty)
            return 0;

        return int.TryParse(value.ToString(), out var count) ? count : 0;
    }
}
