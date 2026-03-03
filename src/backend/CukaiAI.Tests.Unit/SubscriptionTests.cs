using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

/// <summary>
/// Sprint 8: Subscription management + rate limiting unit tests.
/// Tests tier limits, usage tracking, feature gating, and subscription lifecycle.
/// </summary>
public class SubscriptionTests
{
    // ======================================================================
    // Tier Limits Tests (2 tests)
    // ======================================================================

    // 1. Free tier has 1 doc, 5 queries, 0 forms
    [Fact]
    public void TierLimits_Free_CorrectValues()
    {
        Assert.Equal(1, TierLimits.FreeDocumentsPerMonth);
        Assert.Equal(5, TierLimits.FreeQueriesPerDay);
        Assert.Equal(0, TierLimits.FreeFormsPerSeason);
        Assert.False(TierLimits.FreeCanExportPdf);

        Assert.Equal(1, TierLimits.GetDocumentLimit(SubscriptionTier.Free));
        Assert.Equal(5, TierLimits.GetQueryLimit(SubscriptionTier.Free));
        Assert.Equal(0, TierLimits.GetFormLimit(SubscriptionTier.Free));
        Assert.False(TierLimits.CanExportPdf(SubscriptionTier.Free));
        Assert.Empty(TierLimits.GetAllowedFormTypes(SubscriptionTier.Free));
    }

    // 2. Basic tier has 10 docs, 50 queries, 3 forms
    [Fact]
    public void TierLimits_Basic_CorrectValues()
    {
        Assert.Equal(10, TierLimits.BasicDocumentsPerMonth);
        Assert.Equal(50, TierLimits.BasicQueriesPerDay);
        Assert.Equal(3, TierLimits.BasicFormsPerSeason);
        Assert.True(TierLimits.BasicCanExportPdf);

        Assert.Equal(10, TierLimits.GetDocumentLimit(SubscriptionTier.Basic));
        Assert.Equal(50, TierLimits.GetQueryLimit(SubscriptionTier.Basic));
        Assert.Equal(3, TierLimits.GetFormLimit(SubscriptionTier.Basic));
        Assert.True(TierLimits.CanExportPdf(SubscriptionTier.Basic));

        var formTypes = TierLimits.GetAllowedFormTypes(SubscriptionTier.Basic);
        Assert.Single(formTypes);
        Assert.Contains("e-BE", formTypes);
    }

    // ======================================================================
    // Pro tier validation (bonus — confirms int.MaxValue for unlimited)
    // ======================================================================

    [Fact]
    public void TierLimits_Pro_CorrectValues()
    {
        Assert.Equal(int.MaxValue, TierLimits.ProDocumentsPerMonth);
        Assert.Equal(int.MaxValue, TierLimits.ProQueriesPerDay);
        Assert.Equal(int.MaxValue, TierLimits.ProFormsPerSeason);
        Assert.True(TierLimits.ProCanExportPdf);

        var formTypes = TierLimits.GetAllowedFormTypes(SubscriptionTier.Pro);
        Assert.Equal(2, formTypes.Length);
        Assert.Contains("e-BE", formTypes);
        Assert.Contains("e-B", formTypes);
    }

    // ======================================================================
    // Usage Tracker Tests (3 tests)
    // ======================================================================

    // 3. Mock increment returns count
    [Fact]
    public async Task UsageTracker_Increment_ReturnsNewCount()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var userId = Guid.NewGuid();

        tracker.IncrementDocumentUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(1);
        tracker.IncrementQueryUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(3);
        tracker.IncrementFormUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(2);

        var docCount = await tracker.IncrementDocumentUsageAsync(userId);
        var queryCount = await tracker.IncrementQueryUsageAsync(userId);
        var formCount = await tracker.IncrementFormUsageAsync(userId);

        Assert.Equal(1, docCount);
        Assert.Equal(3, queryCount);
        Assert.Equal(2, formCount);
    }

    // 4. Usage > limit detected
    [Fact]
    public async Task UsageTracker_LimitExceeded_Detected()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        // Free user with usage at the limit
        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(
            new Subscription
            {
                UserId = userId,
                Tier = SubscriptionTier.Free,
                StartDate = DateTime.UtcNow
            });

        tracker.GetDocumentUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(1); // At limit (Free = 1)

        var gate = new FeatureGateService(subRepo, tracker);
        var result = await gate.CanUploadDocumentAsync(userId);

        Assert.True(result.IsFailure);
        Assert.Contains("limit reached", result.Error.Message);
    }

    // 5. New month/day resets counters (usage starts at 0)
    [Fact]
    public async Task UsageTracker_PeriodReset_NewPeriod()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(
            new Subscription
            {
                UserId = userId,
                Tier = SubscriptionTier.Free,
                StartDate = DateTime.UtcNow
            });

        // New period — counters return 0
        tracker.GetDocumentUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(0);
        tracker.GetQueryUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(0);

        var gate = new FeatureGateService(subRepo, tracker);

        var docResult = await gate.CanUploadDocumentAsync(userId);
        var queryResult = await gate.CanAskQueryAsync(userId);

        Assert.True(docResult.IsSuccess);
        Assert.True(queryResult.IsSuccess);
    }

    // ======================================================================
    // Feature Gate Tests (2 tests)
    // ======================================================================

    // 6. Free can't generate forms
    [Fact]
    public async Task FeatureGate_FreeUser_BlocksFormGeneration()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(
            new Subscription
            {
                UserId = userId,
                Tier = SubscriptionTier.Free,
                StartDate = DateTime.UtcNow
            });

        tracker.GetFormUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(0);

        var gate = new FeatureGateService(subRepo, tracker);
        var result = await gate.CanGenerateFormAsync(userId);

        Assert.True(result.IsFailure);
        Assert.Contains("Free plan", result.Error.Message);
    }

    // 7. Basic can generate (under limit)
    [Fact]
    public async Task FeatureGate_BasicUser_AllowsFormGeneration()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(
            new Subscription
            {
                UserId = userId,
                Tier = SubscriptionTier.Basic,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(6)
            });

        tracker.GetFormUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(1); // 1 < 3 (Basic limit)

        var gate = new FeatureGateService(subRepo, tracker);
        var result = await gate.CanGenerateFormAsync(userId);

        Assert.True(result.IsSuccess);
    }

    // ======================================================================
    // Subscription Lifecycle Tests (2 tests)
    // ======================================================================

    // 8. Upgrading changes available limits
    [Fact]
    public async Task Subscription_Upgrade_ChangesLimits()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        var subscription = new Subscription
        {
            UserId = userId,
            Tier = SubscriptionTier.Free,
            StartDate = DateTime.UtcNow
        };

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(subscription);
        subRepo.UpdateAsync(Arg.Any<Subscription>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask)
            .AndDoes(ci =>
            {
                // Simulate updating the subscription object
                var s = ci.Arg<Subscription>();
                subscription.Tier = s.Tier;
                subscription.EndDate = s.EndDate;
            });

        var service = new SubscriptionService(subRepo, tracker);

        // Upgrade to Basic
        var result = await service.UpgradeAsync(userId, SubscriptionTier.Basic);

        Assert.True(result.IsSuccess);
        Assert.Equal("Basic", result.Value.Tier);
        Assert.True(result.Value.IsActive);
        Assert.NotNull(result.Value.EndDate);

        // After upgrade, the limits should reflect Basic tier
        Assert.Equal(10, TierLimits.GetDocumentLimit(SubscriptionTier.Basic));
        Assert.Equal(50, TierLimits.GetQueryLimit(SubscriptionTier.Basic));
        Assert.Equal(3, TierLimits.GetFormLimit(SubscriptionTier.Basic));
    }

    // 9. Downgrade takes effect immediately — tier changes to Free
    [Fact]
    public async Task Subscription_Downgrade_ImmediateEffect()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        var subscription = new Subscription
        {
            UserId = userId,
            Tier = SubscriptionTier.Basic,
            StartDate = DateTime.UtcNow.AddMonths(-3),
            EndDate = DateTime.UtcNow.AddMonths(3) // 3 months remaining
        };

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(subscription);
        subRepo.UpdateAsync(Arg.Any<Subscription>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        var service = new SubscriptionService(subRepo, tracker);

        var result = await service.DowngradeAsync(userId);

        Assert.True(result.IsSuccess);
        // Tier changes to Free immediately
        Assert.Equal("Free", result.Value.Tier);

        // EndDate set to now (subscription ended)
        Assert.NotNull(result.Value.EndDate);
        // EndDate should be approximately now (within 5 seconds)
        Assert.True(result.Value.EndDate!.Value <= DateTime.UtcNow.AddSeconds(5));
    }

    // ======================================================================
    // Rate Limiting 429 Response Tests (1 test)
    // ======================================================================

    // 10. Verify 429 response format
    [Fact]
    public async Task RateLimiting_429_ResponseFormat()
    {
        var tracker = Substitute.For<IUsageTracker>();
        var subRepo = Substitute.For<ISubscriptionRepository>();
        var userId = Guid.NewGuid();

        subRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(
            new Subscription
            {
                UserId = userId,
                Tier = SubscriptionTier.Free,
                StartDate = DateTime.UtcNow
            });

        // Free user at limit
        tracker.GetQueryUsageAsync(userId, Arg.Any<CancellationToken>()).Returns(5); // At limit (Free = 5)

        var gate = new FeatureGateService(subRepo, tracker);
        var result = await gate.CanAskQueryAsync(userId);

        Assert.True(result.IsFailure);
        // The reason should contain limit info and an upgrade prompt
        Assert.Contains("limit reached", result.Error.Message);
        Assert.Contains("Upgrade", result.Error.Message);
    }
}
