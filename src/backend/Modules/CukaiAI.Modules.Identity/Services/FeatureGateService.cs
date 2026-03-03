using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.Modules.Identity.Services;

/// <summary>
/// Checks whether a user's subscription tier allows a given operation
/// based on their current usage counters and tier limits.
/// </summary>
public class FeatureGateService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUsageTracker _usageTracker;

    public FeatureGateService(
        ISubscriptionRepository subscriptionRepository,
        IUsageTracker usageTracker)
    {
        _subscriptionRepository = subscriptionRepository;
        _usageTracker = usageTracker;
    }

    public async Task<Result> CanUploadDocumentAsync(
        Guid userId, CancellationToken ct = default)
    {
        var tier = await GetTierAsync(userId, ct);
        var limit = TierLimits.GetDocumentLimit(tier);
        var used = await _usageTracker.GetDocumentUsageAsync(userId, ct);

        if (used >= limit)
        {
            return DomainErrors.FeatureGate.DocumentLimitReached(limit);
        }

        return Result.Success();
    }

    public async Task<Result> CanAskQueryAsync(
        Guid userId, CancellationToken ct = default)
    {
        var tier = await GetTierAsync(userId, ct);
        var limit = TierLimits.GetQueryLimit(tier);
        var used = await _usageTracker.GetQueryUsageAsync(userId, ct);

        if (used >= limit)
        {
            return DomainErrors.FeatureGate.QueryLimitReached(limit);
        }

        return Result.Success();
    }

    public async Task<Result> CanGenerateFormAsync(
        Guid userId, CancellationToken ct = default)
    {
        var tier = await GetTierAsync(userId, ct);
        var limit = TierLimits.GetFormLimit(tier);

        if (limit == 0)
        {
            return DomainErrors.FeatureGate.FormNotAvailable();
        }

        var used = await _usageTracker.GetFormUsageAsync(userId, ct);

        if (used >= limit)
        {
            return DomainErrors.FeatureGate.FormLimitReached(limit);
        }

        return Result.Success();
    }

    public async Task<Result> CanExportPdfAsync(
        Guid userId, CancellationToken ct = default)
    {
        var tier = await GetTierAsync(userId, ct);

        if (!TierLimits.CanExportPdf(tier))
        {
            return DomainErrors.FeatureGate.PdfExportNotAvailable();
        }

        return Result.Success();
    }

    private async Task<SubscriptionTier> GetTierAsync(Guid userId, CancellationToken ct)
    {
        var subscription = await _subscriptionRepository.GetByUserIdAsync(userId, ct);

        if (subscription is null || !subscription.IsActive)
            return SubscriptionTier.Free;

        return subscription.Tier;
    }
}
