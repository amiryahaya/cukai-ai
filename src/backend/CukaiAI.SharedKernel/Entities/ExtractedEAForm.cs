namespace CukaiAI.SharedKernel.Entities;

public class ExtractedEAForm
{
    public string? EmployerName { get; set; }
    public string? EmployerTin { get; set; }
    public string? EmployeeName { get; set; }
    public string? EmployeeIcNumber { get; set; }
    public string? EmployeeTin { get; set; }

    public decimal? GrossSalary { get; set; }        // Pendapatan Kasar
    public decimal? EpfEmployee { get; set; }          // KWSP pekerja
    public decimal? SocsoEmployee { get; set; }        // PERKESO pekerja
    public decimal? EisEmployee { get; set; }          // SIP/EIS
    public decimal? PcbAmount { get; set; }            // PCB/MTD
    public decimal? BenefitsInKind { get; set; }       // BIK
    public decimal? Vola { get; set; }                 // VOLA
    public decimal? TaxExemptAllowances { get; set; }

    public int AssessmentYear { get; set; }
    public Dictionary<string, double> FieldConfidence { get; set; } = new();
}
