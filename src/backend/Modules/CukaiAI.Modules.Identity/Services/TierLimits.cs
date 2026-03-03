using CukaiAI.SharedKernel.Enums;

namespace CukaiAI.Modules.Identity.Services;

/// <summary>
/// Static class defining tier limits as constants for the subscription tiers.
/// </summary>
public static class TierLimits
{
    public const int FreeDocumentsPerMonth = 1;
    public const int FreeQueriesPerDay = 5;
    public const int FreeFormsPerSeason = 0;
    public const bool FreeCanExportPdf = false;

    public const int BasicDocumentsPerMonth = 10;
    public const int BasicQueriesPerDay = 50;
    public const int BasicFormsPerSeason = 3;
    public const bool BasicCanExportPdf = true;

    public const int ProDocumentsPerMonth = int.MaxValue;
    public const int ProQueriesPerDay = int.MaxValue;
    public const int ProFormsPerSeason = int.MaxValue;
    public const bool ProCanExportPdf = true;

    public static int GetDocumentLimit(SubscriptionTier tier) => tier switch
    {
        SubscriptionTier.Free => FreeDocumentsPerMonth,
        SubscriptionTier.Basic => BasicDocumentsPerMonth,
        SubscriptionTier.Pro => ProDocumentsPerMonth,
        _ => FreeDocumentsPerMonth
    };

    public static int GetQueryLimit(SubscriptionTier tier) => tier switch
    {
        SubscriptionTier.Free => FreeQueriesPerDay,
        SubscriptionTier.Basic => BasicQueriesPerDay,
        SubscriptionTier.Pro => ProQueriesPerDay,
        _ => FreeQueriesPerDay
    };

    public static int GetFormLimit(SubscriptionTier tier) => tier switch
    {
        SubscriptionTier.Free => FreeFormsPerSeason,
        SubscriptionTier.Basic => BasicFormsPerSeason,
        SubscriptionTier.Pro => ProFormsPerSeason,
        _ => FreeFormsPerSeason
    };

    public static bool CanExportPdf(SubscriptionTier tier) => tier switch
    {
        SubscriptionTier.Free => FreeCanExportPdf,
        SubscriptionTier.Basic => BasicCanExportPdf,
        SubscriptionTier.Pro => ProCanExportPdf,
        _ => FreeCanExportPdf
    };

    public static string[] GetAllowedFormTypes(SubscriptionTier tier) => tier switch
    {
        SubscriptionTier.Free => [],
        SubscriptionTier.Basic => ["e-BE"],
        SubscriptionTier.Pro => ["e-BE", "e-B"],
        _ => []
    };
}
