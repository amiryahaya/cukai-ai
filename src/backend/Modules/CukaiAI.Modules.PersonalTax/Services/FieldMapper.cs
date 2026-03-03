using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.Modules.PersonalTax.Services;

public class FieldMapper
{
    private readonly ReliefCalculator _reliefCalculator;
    private readonly TaxComputationService _taxComputation;

    public FieldMapper(ReliefCalculator reliefCalculator, TaxComputationService taxComputation)
    {
        _reliefCalculator = reliefCalculator;
        _taxComputation = taxComputation;
    }

    public Result<EBEFormDraft> MapEAToEBE(ExtractedEAForm ea, ReliefSection reliefs, decimal donations, decimal zakatFitrah = 0m)
    {
        return MapEAsToEBE([ea], reliefs, donations, zakatFitrah);
    }

    public Result<EBEFormDraft> MapEAsToEBE(List<ExtractedEAForm> eaForms, ReliefSection reliefs, decimal donations, decimal zakatFitrah = 0m)
    {
        if (eaForms is null || eaForms.Count == 0)
            return DomainErrors.Form.NoEaForms();

        var trail = new List<ComputationStep>();

        decimal employmentIncome = eaForms.Sum(ea => ea.GrossSalary ?? 0m);
        trail.Add(new ComputationStep(
            "B1 Employment Income",
            $"Sum of gross salary from {eaForms.Count} EA form(s)",
            employmentIncome,
            string.Join(" + ", eaForms.Select(ea => $"RM{ea.GrossSalary ?? 0:N2}"))));

        const decimal otherIncome = 0m;
        trail.Add(new ComputationStep(
            "B2-B4 Other Income",
            "Dividends, interest, rental etc. (requires user input)",
            otherIncome,
            "0 (not provided)"));

        decimal aggregateIncome = employmentIncome + otherIncome;
        trail.Add(new ComputationStep(
            "B5 Aggregate Income",
            "Total of all income sources",
            aggregateIncome,
            $"{employmentIncome:N2} + {otherIncome:N2} = {aggregateIncome:N2}"));

        decimal approvedDonations = Math.Min(Math.Max(0, donations), aggregateIncome * 0.10m);
        trail.Add(new ComputationStep(
            "F Approved Donations",
            "Gifts/contributions to approved institutions (Section 44(6) ITA 1967, capped at 10% of aggregate income)",
            approvedDonations,
            $"min(RM{Math.Max(0, donations):N2}, 10% × RM{aggregateIncome:N2}) = RM{approvedDonations:N2}"));

        var cappedReliefs = _reliefCalculator.ValidateAndCap(reliefs);
        decimal totalRelief = _reliefCalculator.CalculateTotal(cappedReliefs);
        trail.Add(new ComputationStep(
            "G Total Relief",
            "Sum of all 22 relief categories (after caps applied)",
            totalRelief,
            $"G1({cappedReliefs.Individual:N0}) + G17({cappedReliefs.EpfAndInsurance:N0}) + G20({cappedReliefs.SocsoEis:N0}) + others = {totalRelief:N2}"));

        decimal chargeableIncome = Math.Max(0, aggregateIncome - approvedDonations - totalRelief);
        trail.Add(new ComputationStep(
            "Chargeable Income",
            "Aggregate income minus donations and reliefs",
            chargeableIncome,
            $"{aggregateIncome:N2} - {approvedDonations:N2} - {totalRelief:N2} = {chargeableIncome:N2}"));

        var taxResult = _taxComputation.ComputeTax(chargeableIncome);
        trail.AddRange(taxResult.Steps);

        decimal rebate = _taxComputation.ComputeRebate(chargeableIncome);
        trail.Add(new ComputationStep(
            "Rebate",
            chargeableIncome <= 35_000m
                ? "RM400 rebate (chargeable income <= RM35,000)"
                : "No rebate (chargeable income > RM35,000)",
            rebate,
            $"Chargeable RM{chargeableIncome:N2} {(chargeableIncome <= 35_000m ? "<=" : ">")} RM35,000 → rebate RM{rebate:N2}"));

        decimal section110Credits = eaForms.Sum(ea => ea.PcbAmount ?? 0m);
        trail.Add(new ComputationStep(
            "Section 110 Credits",
            $"PCB/MTD from {eaForms.Count} EA form(s)",
            section110Credits,
            string.Join(" + ", eaForms.Select(ea => $"RM{ea.PcbAmount ?? 0:N2}"))));

        decimal taxAfterRebate = Math.Max(0, taxResult.TotalTax - rebate);
        decimal taxPayable = _taxComputation.ComputeTaxPayable(
            taxResult.TotalTax, rebate, zakatFitrah, section110Credits);

        trail.Add(new ComputationStep(
            "Tax Payable",
            taxPayable < 0 ? "REFUND due — PCB exceeds tax liability" : "Tax balance payable",
            taxPayable,
            $"{taxResult.TotalTax:N2} - {rebate:N2} (rebate) - {zakatFitrah:N2} (zakat) - {section110Credits:N2} (PCB) = {taxPayable:N2}"));

        int assessmentYear = eaForms.First().AssessmentYear;

        return new EBEFormDraft
        {
            Id = Guid.NewGuid(),
            UserId = Guid.Empty,
            AssessmentYear = assessmentYear,
            GeneratedAt = DateTime.UtcNow,
            EmploymentIncome = employmentIncome,
            OtherIncome = otherIncome,
            AggregateIncome = aggregateIncome,
            ApprovedDonations = approvedDonations,
            Reliefs = cappedReliefs,
            TotalRelief = totalRelief,
            ChargeableIncome = chargeableIncome,
            TaxOnFirstBracket = taxResult.TaxOnFirstBracket,
            TaxOnRemainder = taxResult.TaxOnRemainder,
            TotalTax = taxResult.TotalTax,
            Rebate = rebate,
            ZakatFitrah = zakatFitrah,
            TaxAfterRebate = taxAfterRebate,
            Section110Credits = section110Credits,
            TaxPayable = taxPayable,
            ComputationTrail = trail
        };
    }
}
