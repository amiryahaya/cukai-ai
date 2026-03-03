using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.Extraction;

/// <summary>
/// Validates extracted EA form data against known Malaysian tax rules.
/// Returns warnings (not errors) — extraction results are still stored even with warnings.
/// </summary>
public class EAFormValidator : IEAFormValidator
{
    // SOCSO maximum: RM350/month = RM4,200/year
    private const decimal SocsoMaxAnnual = 4200.00m;

    // EIS maximum: RM9.90/month = RM118.80/year (updated rate)
    private const decimal EisMaxMonthly = 9.90m;

    // EPF employee contribution rate: 11% (standard for most employees)
    private const decimal EpfStandardRate = 0.11m;

    // EPF deviation tolerance: 2%
    private const decimal EpfDeviationTolerance = 0.02m;

    // Assessment year valid range
    private const int MinAssessmentYear = 2020;
    private const int MaxAssessmentYear = 2026;

    public List<ValidationWarning> Validate(ExtractedEAForm form)
    {
        var warnings = new List<ValidationWarning>();

        // GrossSalary should be > 0
        if (form.GrossSalary is null or <= 0)
        {
            warnings.Add(new ValidationWarning(
                "GrossSalary",
                "Gross salary is missing or zero. This is a required field on the EA form.",
                "High"));
        }

        // EPF should be approximately 11% of gross salary
        if (form.GrossSalary is > 0 && form.EpfEmployee is not null)
        {
            var expectedEpf = form.GrossSalary.Value * EpfStandardRate;
            var actualRate = form.EpfEmployee.Value / form.GrossSalary.Value;
            var deviation = Math.Abs(actualRate - EpfStandardRate);

            if (deviation > EpfDeviationTolerance)
            {
                warnings.Add(new ValidationWarning(
                    "EpfEmployee",
                    $"EPF contribution ({actualRate:P1}) deviates from the standard 11% rate by more than 2%. " +
                    $"Expected approximately RM{expectedEpf:N2}, got RM{form.EpfEmployee.Value:N2}.",
                    "Medium"));
            }
        }

        // SOCSO should not exceed annual maximum
        if (form.SocsoEmployee is > SocsoMaxAnnual)
        {
            warnings.Add(new ValidationWarning(
                "SocsoEmployee",
                $"SOCSO contribution (RM{form.SocsoEmployee.Value:N2}) exceeds the annual maximum of RM{SocsoMaxAnnual:N2} (RM350/month).",
                "Medium"));
        }

        // EIS should not exceed monthly maximum
        if (form.EisEmployee is > EisMaxMonthly * 12)
        {
            warnings.Add(new ValidationWarning(
                "EisEmployee",
                $"EIS contribution (RM{form.EisEmployee.Value:N2}) exceeds the expected annual maximum of RM{EisMaxMonthly * 12:N2} (RM{EisMaxMonthly}/month).",
                "Medium"));
        }

        // No negative amounts
        CheckNonNegative(form.GrossSalary, "GrossSalary", warnings);
        CheckNonNegative(form.EpfEmployee, "EpfEmployee", warnings);
        CheckNonNegative(form.SocsoEmployee, "SocsoEmployee", warnings);
        CheckNonNegative(form.EisEmployee, "EisEmployee", warnings);
        CheckNonNegative(form.PcbAmount, "PcbAmount", warnings);
        CheckNonNegative(form.BenefitsInKind, "BenefitsInKind", warnings);
        CheckNonNegative(form.Vola, "Vola", warnings);
        CheckNonNegative(form.TaxExemptAllowances, "TaxExemptAllowances", warnings);

        // Assessment year should be reasonable
        if (form.AssessmentYear < MinAssessmentYear || form.AssessmentYear > MaxAssessmentYear)
        {
            warnings.Add(new ValidationWarning(
                "AssessmentYear",
                $"Assessment year {form.AssessmentYear} is outside the expected range ({MinAssessmentYear}-{MaxAssessmentYear}).",
                "High"));
        }

        // PCB should not exceed gross salary
        if (form.PcbAmount is not null && form.GrossSalary is not null && form.PcbAmount > form.GrossSalary)
        {
            warnings.Add(new ValidationWarning(
                "PcbAmount",
                $"PCB/MTD amount (RM{form.PcbAmount.Value:N2}) exceeds gross salary (RM{form.GrossSalary.Value:N2}). This is unusual.",
                "High"));
        }

        // Missing TIN warning
        if (string.IsNullOrWhiteSpace(form.EmployeeTin))
        {
            warnings.Add(new ValidationWarning(
                "EmployeeTin",
                "Employee TIN is missing. TIN is required for e-Filing.",
                "Medium"));
        }

        return warnings;
    }

    private static void CheckNonNegative(decimal? value, string fieldName, List<ValidationWarning> warnings)
    {
        if (value is < 0)
        {
            warnings.Add(new ValidationWarning(
                fieldName,
                $"{fieldName} has a negative value (RM{value.Value:N2}). Amounts on EA forms should be non-negative.",
                "High"));
        }
    }
}
