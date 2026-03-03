using CukaiAI.SharedKernel.Enums;

namespace CukaiAI.SharedKernel.Entities;

public class TaxProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string? TinNumber { get; set; }
    public string? IcNumber { get; set; }
    public AssessmentType AssessmentType { get; set; } = AssessmentType.SelfAssessment;
    public bool IsResident { get; set; } = true;
    public int AssessmentYear { get; set; }
    public bool HasBusinessIncome { get; set; }
}
