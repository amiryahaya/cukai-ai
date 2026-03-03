using CukaiAI.SharedKernel.Enums;

namespace CukaiAI.SharedKernel.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public Language PreferredLanguage { get; set; } = Language.EN;
    public bool IsActive { get; set; } = true;

    public TaxProfile? TaxProfile { get; set; }
    public Subscription? Subscription { get; set; }
    public List<Document> Documents { get; set; } = [];
}
