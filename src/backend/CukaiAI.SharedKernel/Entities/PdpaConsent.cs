namespace CukaiAI.SharedKernel.Entities;

/// <summary>
/// Records user consent under Malaysia's Personal Data Protection Act 2010 (PDPA).
/// All three consent categories are mandatory before users can access protected endpoints.
/// Consent is immutable once recorded — new consent creates a new record.
/// </summary>
public class PdpaConsent : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>Consent to collect personal data (IC, TIN, income details).</summary>
    public bool DataCollectionConsent { get; set; }

    /// <summary>Consent to process personal data (tax computation, form filling).</summary>
    public bool DataProcessingConsent { get; set; }

    /// <summary>Consent to store personal data (encrypted at rest, 7-year retention).</summary>
    public bool DataStorageConsent { get; set; }

    /// <summary>Timestamp when user gave consent.</summary>
    public DateTime ConsentedAt { get; set; }

    /// <summary>IP address of the user at time of consent (for audit trail).</summary>
    public string IpAddress { get; set; } = string.Empty;
}
