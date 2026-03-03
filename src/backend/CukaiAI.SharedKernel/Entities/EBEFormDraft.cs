namespace CukaiAI.SharedKernel.Entities;

/// <summary>
/// Strongly-typed model matching Borang BE 2024 (e-BE) structure.
/// Represents a draft e-BE form generated from extracted EA form data.
/// Users review and submit to LHDN themselves — CukaiAI does NOT file on their behalf.
/// </summary>
public class EBEFormDraft
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int AssessmentYear { get; set; }
    public DateTime GeneratedAt { get; set; }

    // Bahagian B: Income
    public decimal EmploymentIncome { get; set; }         // B1
    public decimal OtherIncome { get; set; }              // B2-B4 (dividends, interest, rent etc)
    public decimal AggregateIncome { get; set; }          // B5

    // Bahagian F: Donations/Gifts
    public decimal ApprovedDonations { get; set; }        // F1-F7 total

    // Bahagian G: Reliefs (22 categories)
    public ReliefSection Reliefs { get; set; } = new();

    // Bahagian H-L: Computation
    public decimal TotalRelief { get; set; }
    public decimal ChargeableIncome { get; set; }
    public decimal TaxOnFirstBracket { get; set; }
    public decimal TaxOnRemainder { get; set; }
    public decimal TotalTax { get; set; }
    public decimal Rebate { get; set; }                   // RM400 if chargeable < RM35K
    public decimal ZakatFitrah { get; set; }
    public decimal TaxAfterRebate { get; set; }
    public decimal Section110Credits { get; set; }        // PCB/MTD
    public decimal TaxPayable { get; set; }               // positive = owe, negative = refund

    public List<ComputationStep> ComputationTrail { get; set; } = [];
}

/// <summary>
/// The 22 relief categories in Bahagian G of Borang BE.
/// Each property corresponds to a G-code (G1-G22) with the statutory cap for YA 2023-2025.
/// </summary>
public class ReliefSection
{
    public decimal Individual { get; set; } = 9000;       // G1: always RM9,000
    public decimal DisabledIndividual { get; set; }       // G2: RM6,000
    public decimal Spouse { get; set; }                   // G3: max RM4,000
    public decimal DisabledSpouse { get; set; }           // G4: RM5,000
    public decimal EducationFees { get; set; }            // G5: max RM7,000
    public decimal MedicalParents { get; set; }           // G6: max RM8,000
    public decimal MedicalSelfSpouseChild { get; set; }   // G7: max RM10,000
    public decimal DisabledEquipment { get; set; }        // G8: max RM6,000
    public decimal Lifestyle { get; set; }                // G9: max RM2,500
    public decimal LifestyleSports { get; set; }          // G10: max RM1,000
    public decimal Breastfeeding { get; set; }            // G11: max RM1,000
    public decimal ChildcarePreschool { get; set; }       // G12: max RM3,000
    public decimal SSPN { get; set; }                     // G13: max RM8,000
    public decimal HousingLoanInterest { get; set; }      // G14: max RM7,000
    public decimal EVChargingFacilities { get; set; }     // G15: max RM2,500
    public decimal Child { get; set; }                    // G16: RM2,000 per child (no global cap)
    public decimal EpfAndInsurance { get; set; }          // G17: max RM7,000
    public decimal PRS { get; set; }                      // G18: max RM3,000
    public decimal EducationMedicalInsurance { get; set; } // G19: max RM3,000
    public decimal SocsoEis { get; set; }                 // G20: max RM350
    public decimal DomesticTravelExpenses { get; set; }   // G21: max RM1,000
    public decimal ElectricVehicle { get; set; }          // G22: max RM100,000
}

/// <summary>
/// A single step in the tax computation audit trail.
/// Provides full transparency for users reviewing their draft.
/// </summary>
public record ComputationStep(string Step, string Description, decimal Amount, string Formula);
