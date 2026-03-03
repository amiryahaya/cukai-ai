using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Repository for subscription data persistence.
/// </summary>
public interface ISubscriptionRepository
{
    Task<Subscription?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(Subscription subscription, CancellationToken ct = default);
}
