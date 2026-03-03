using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CukaiAI.Infrastructure.Repositories;

/// <summary>
/// EF Core repository for subscription data persistence.
/// </summary>
public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly CukaiDbContext _context;

    public SubscriptionRepository(CukaiDbContext context)
    {
        _context = context;
    }

    public async Task<Subscription?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
    }

    public async Task UpdateAsync(Subscription subscription, CancellationToken ct = default)
    {
        subscription.UpdatedAt = DateTime.UtcNow;
        _context.Subscriptions.Update(subscription);
        await _context.SaveChangesAsync(ct);
    }
}
