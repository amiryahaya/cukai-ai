namespace CukaiAI.Modules.Identity.DTOs;

public record SubscriptionDto(
    string Tier,
    bool IsActive,
    DateTime StartDate,
    DateTime? EndDate);

public record UsageSummaryDto(
    int DocumentsUsed,
    int DocumentsLimit,
    int QueriesUsed,
    int QueriesLimit,
    int FormsUsed,
    int FormsLimit,
    bool CanExportPdf);

public record UpgradeRequest(string Tier);
