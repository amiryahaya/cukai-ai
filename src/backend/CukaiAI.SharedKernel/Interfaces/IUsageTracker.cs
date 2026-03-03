namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Tracks per-user usage counters for subscription feature gating.
/// Backed by Redis with appropriate TTLs for each counter type.
/// </summary>
public interface IUsageTracker
{
    Task<int> IncrementDocumentUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> IncrementQueryUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> IncrementFormUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> GetDocumentUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> GetQueryUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> GetFormUsageAsync(Guid userId, CancellationToken ct = default);
}
