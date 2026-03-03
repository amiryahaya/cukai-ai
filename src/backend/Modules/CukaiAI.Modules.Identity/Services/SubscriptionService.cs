using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.Modules.Identity.Services;

/// <summary>
/// Manages subscription lifecycle: querying, upgrading, downgrading, and usage summaries.
/// </summary>
public class SubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUsageTracker _usageTracker;

    public SubscriptionService(
        ISubscriptionRepository subscriptionRepository,
        IUsageTracker usageTracker)
    {
        _subscriptionRepository = subscriptionRepository;
        _usageTracker = usageTracker;
    }

    public async Task<Result<SubscriptionDto>> GetSubscriptionAsync(
        Guid userId, CancellationToken ct = default)
    {
        var subscription = await _subscriptionRepository.GetByUserIdAsync(userId, ct);

        if (subscription is null)
        {
            return new SubscriptionDto(
                Tier: SubscriptionTier.Free.ToString(),
                IsActive: true,
                StartDate: DateTime.UtcNow,
                EndDate: null);
        }

        return new SubscriptionDto(
            Tier: subscription.Tier.ToString(),
            IsActive: subscription.IsActive,
            StartDate: subscription.StartDate,
            EndDate: subscription.EndDate);
    }

    public async Task<Result<SubscriptionDto>> UpgradeAsync(
        Guid userId, SubscriptionTier tier, CancellationToken ct = default)
    {
        if (tier == SubscriptionTier.Free)
            return DomainErrors.Subscription.CannotUpgradeToFree();

        var subscription = await _subscriptionRepository.GetByUserIdAsync(userId, ct);
        if (subscription is null)
            return DomainErrors.Subscription.NotFound();

        subscription.Tier = tier;
        subscription.StartDate = DateTime.UtcNow;
        subscription.EndDate = DateTime.UtcNow.AddMonths(6);
        subscription.UpdatedAt = DateTime.UtcNow;

        await _subscriptionRepository.UpdateAsync(subscription, ct);

        return new SubscriptionDto(
            Tier: subscription.Tier.ToString(),
            IsActive: subscription.IsActive,
            StartDate: subscription.StartDate,
            EndDate: subscription.EndDate);
    }

    public async Task<Result<SubscriptionDto>> DowngradeAsync(
        Guid userId, CancellationToken ct = default)
    {
        var subscription = await _subscriptionRepository.GetByUserIdAsync(userId, ct);
        if (subscription is null)
            return DomainErrors.Subscription.NotFound();

        if (subscription.Tier == SubscriptionTier.Free)
            return DomainErrors.Subscription.AlreadyFree();

        subscription.Tier = SubscriptionTier.Free;
        subscription.EndDate = subscription.EndDate.HasValue && subscription.EndDate.Value > DateTime.UtcNow
            ? DateTime.UtcNow  // End active subscription immediately
            : null;
        subscription.UpdatedAt = DateTime.UtcNow;
        await _subscriptionRepository.UpdateAsync(subscription, ct);

        return new SubscriptionDto(
            Tier: subscription.Tier.ToString(),
            IsActive: subscription.IsActive,
            StartDate: subscription.StartDate,
            EndDate: subscription.EndDate);
    }

    public async Task<Result<UsageSummaryDto>> GetUsageSummaryAsync(
        Guid userId, CancellationToken ct = default)
    {
        var subscription = await _subscriptionRepository.GetByUserIdAsync(userId, ct);
        var tier = (subscription?.IsActive == true) ? subscription.Tier : SubscriptionTier.Free;

        var documentsUsed = await _usageTracker.GetDocumentUsageAsync(userId, ct);
        var queriesUsed = await _usageTracker.GetQueryUsageAsync(userId, ct);
        var formsUsed = await _usageTracker.GetFormUsageAsync(userId, ct);

        return new UsageSummaryDto(
            DocumentsUsed: documentsUsed,
            DocumentsLimit: TierLimits.GetDocumentLimit(tier),
            QueriesUsed: queriesUsed,
            QueriesLimit: TierLimits.GetQueryLimit(tier),
            FormsUsed: formsUsed,
            FormsLimit: TierLimits.GetFormLimit(tier),
            CanExportPdf: TierLimits.CanExportPdf(tier));
    }
}
