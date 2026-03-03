using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.Tests.Unit;

/// <summary>
/// Sprint 6: Form Filler Engine unit tests.
/// Tests tax computation, relief calculator, and field mapper.
/// All tax amounts are verified against the LHDN progressive rate table for YA 2023-2025.
/// </summary>
public class FormFillerTests
{
    private readonly TaxComputationService _taxService = new();
    private readonly ReliefCalculator _reliefCalculator = new();
    private readonly FieldMapper _fieldMapper = new(new ReliefCalculator(), new TaxComputationService());

    // ======================================================================
    // Tax Computation Tests (6 tests)
    // ======================================================================

    // 1. Zero income → zero tax
    [Fact]
    public void TaxComputation_ZeroIncome_ZeroTax()
    {
        var result = _taxService.ComputeTax(0m);

        Assert.Equal(0m, result.TotalTax);
        Assert.Equal(0m, result.TaxOnFirstBracket);
        Assert.Equal(0m, result.TaxOnRemainder);
    }

    // 2. RM5,000 falls entirely in the 0% bracket
    [Fact]
    public void TaxComputation_5000_ZeroTax()
    {
        var result = _taxService.ComputeTax(5_000m);

        Assert.Equal(0m, result.TotalTax);
    }

    // 3. RM20,000: 0 + (15,000 × 1%) = RM150
    [Fact]
    public void TaxComputation_20000_150Tax()
    {
        var result = _taxService.ComputeTax(20_000m);

        Assert.Equal(150m, result.TotalTax);
    }

    // 4. RM50,000: 0 + 150 + 450 + 900 = RM1,500
    [Fact]
    public void TaxComputation_50000_1500Tax()
    {
        var result = _taxService.ComputeTax(50_000m);

        Assert.Equal(1_500m, result.TotalTax);
    }

    // 5. RM100,000: 1,500 + 2,200 + 5,700 = RM9,400
    [Fact]
    public void TaxComputation_100000_TaxExact()
    {
        var result = _taxService.ComputeTax(100_000m);

        Assert.Equal(9_400m, result.TotalTax);
    }

    // 6. RM400,000: 9,400 + 75,000 = RM84,400
    [Fact]
    public void TaxComputation_400000_TaxExact()
    {
        var result = _taxService.ComputeTax(400_000m);

        Assert.Equal(84_400m, result.TotalTax);
    }

    // ======================================================================
    // Rebate / Zakat / PCB Tests (4 tests)
    // ======================================================================

    // 7. Chargeable income ≤ RM35,000 → RM400 rebate
    [Fact]
    public void Rebate_Under35K_400Rebate()
    {
        var rebate = _taxService.ComputeRebate(35_000m);

        Assert.Equal(400m, rebate);
    }

    // 8. Chargeable income > RM35,000 → no rebate
    [Fact]
    public void Rebate_Over35K_NoRebate()
    {
        var rebate = _taxService.ComputeRebate(35_001m);

        Assert.Equal(0m, rebate);
    }

    // 9. Zakat is deducted from tax
    [Fact]
    public void ZakatDeducted_FromTax()
    {
        // Total tax RM1,500 (RM50K chargeable), no rebate, zakat RM500, no PCB
        decimal taxPayable = _taxService.ComputeTaxPayable(1_500m, 0m, 500m, 0m);

        // 1,500 - 0 (rebate) - 500 (zakat) - 0 (PCB) = 1,000
        Assert.Equal(1_000m, taxPayable);
    }

    // 10. PCB exceeds tax → negative result (refund)
    [Fact]
    public void PCBBalance_RefundScenario()
    {
        // Total tax RM1,500 (RM50K chargeable), no rebate, no zakat, PCB RM3,000
        decimal taxPayable = _taxService.ComputeTaxPayable(1_500m, 0m, 0m, 3_000m);

        // 1,500 - 0 - 0 - 3,000 = -1,500 (refund)
        Assert.Equal(-1_500m, taxPayable);
    }

    // ======================================================================
    // Relief Calculator Tests (7 tests)
    // ======================================================================

    // 11. G1 Individual relief is always RM9,000
    [Fact]
    public void Relief_Individual_Always9000()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 300m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);

        Assert.Equal(9_000m, reliefs.Individual);
    }

    // 12. G17 EPF capped at RM7,000 (EA EPF = RM10,000 → capped to RM7,000)
    [Fact]
    public void Relief_EPF_Cap7000()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 100_000m,
            EpfEmployee = 10_000m,
            SocsoEmployee = 300m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);

        Assert.Equal(7_000m, reliefs.EpfAndInsurance);
    }

    // 13. G20 SOCSO capped at RM350 (EA SOCSO = RM500 → capped to RM350)
    [Fact]
    public void Relief_SOCSO_Cap350()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 100_000m,
            EpfEmployee = 5_000m,
            SocsoEmployee = 500m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);

        Assert.Equal(350m, reliefs.SocsoEis);
    }

    // 14. G7 Medical combined cap at RM10,000
    [Fact]
    public void Relief_Medical_Combined10000()
    {
        var reliefs = new ReliefSection
        {
            MedicalSelfSpouseChild = 15_000m // Exceeds RM10,000 cap
        };

        var capped = _reliefCalculator.ValidateAndCap(reliefs);

        Assert.Equal(10_000m, capped.MedicalSelfSpouseChild);
    }

    // 15. G9 Lifestyle capped at RM2,500
    [Fact]
    public void Relief_Lifestyle_Cap2500()
    {
        var reliefs = new ReliefSection
        {
            Lifestyle = 5_000m // Exceeds RM2,500 cap
        };

        var capped = _reliefCalculator.ValidateAndCap(reliefs);

        Assert.Equal(2_500m, capped.Lifestyle);
    }

    // 16. Total sum of all reliefs is correct
    [Fact]
    public void Relief_TotalSum_Correct()
    {
        var reliefs = new ReliefSection
        {
            Individual = 9_000m,       // G1
            EpfAndInsurance = 7_000m,  // G17
            SocsoEis = 350m            // G20
        };
        // All others default to 0

        decimal total = _reliefCalculator.CalculateTotal(reliefs);

        Assert.Equal(16_350m, total);
    }

    // 17. G16 Child relief: multiple children, no global cap
    [Fact]
    public void Relief_MultipleChildren_NoCap()
    {
        var reliefs = new ReliefSection
        {
            Child = 6_000m // 3 children × RM2,000 = RM6,000
        };

        var capped = _reliefCalculator.ValidateAndCap(reliefs);

        // G16 has no global cap — value should remain unchanged
        Assert.Equal(6_000m, capped.Child);
    }

    // ======================================================================
    // Field Mapper Tests (4 tests)
    // ======================================================================

    // 18. GrossSalary maps to B1 EmploymentIncome
    [Fact]
    public void FieldMapper_EA_To_B1()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 300m,
            PcbAmount = 5_000m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 0m).Value;

        Assert.Equal(84_000m, draft.EmploymentIncome);
    }

    // 19. Multiple EA forms: sum gross salaries
    [Fact]
    public void FieldMapper_MultipleEAs_Sum()
    {
        var ea1 = new ExtractedEAForm
        {
            GrossSalary = 50_000m,
            EpfEmployee = 5_500m,
            SocsoEmployee = 200m,
            PcbAmount = 2_000m,
            AssessmentYear = 2024
        };
        var ea2 = new ExtractedEAForm
        {
            GrossSalary = 34_000m,
            EpfEmployee = 3_740m,
            SocsoEmployee = 100m,
            PcbAmount = 1_000m,
            AssessmentYear = 2024
        };

        var reliefs = new ReliefSection
        {
            Individual = 9_000m,
            EpfAndInsurance = 7_000m,
            SocsoEis = 300m
        };

        var draft = _fieldMapper.MapEAsToEBE([ea1, ea2], reliefs, 0m).Value;

        Assert.Equal(84_000m, draft.EmploymentIncome);     // 50,000 + 34,000
        Assert.Equal(3_000m, draft.Section110Credits);      // 2,000 + 1,000 PCB
    }

    // 20. Donations mapped to Bahagian F
    [Fact]
    public void FieldMapper_Donations_ToF()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 300m,
            PcbAmount = 5_000m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 1_500m).Value;

        Assert.Equal(1_500m, draft.ApprovedDonations);
    }

    // ======================================================================
    // Batch 1 — New Relief & Tax Tests
    // ======================================================================

    // 22. EIS + SOCSO combined for G20 relief
    [Fact]
    public void Relief_EIS_Plus_SOCSO_Combined()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 200m,
            EisEmployee = 100m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);

        // G20 should be SOCSO (200) + EIS (100) = 300
        Assert.Equal(300m, reliefs.SocsoEis);
    }

    // 23. EIS + SOCSO combined cap at RM350
    [Fact]
    public void Relief_EIS_Plus_SOCSO_CombinedCap350()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 250m,
            EisEmployee = 200m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);

        // G20: SOCSO (250) + EIS (200) = 450 → capped at 350
        Assert.Equal(350m, reliefs.SocsoEis);
    }

    // 24. Zakat deducted from tax via FieldMapper
    [Fact]
    public void FieldMapper_ZakatDeducted()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 300m,
            PcbAmount = 0m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        var draftWithZakat = _fieldMapper.MapEAToEBE(ea, reliefs, 0m, 500m).Value;
        var draftNoZakat = _fieldMapper.MapEAToEBE(ea, reliefs, 0m, 0m).Value;

        // Zakat should reduce tax payable
        Assert.Equal(500m, draftWithZakat.ZakatFitrah);
        Assert.True(draftWithZakat.TaxPayable < draftNoZakat.TaxPayable,
            "Tax payable with zakat should be less than without zakat");
    }

    // 25. Zakat capped at tax-after-rebate
    [Fact]
    public void FieldMapper_ZakatCappedAtTaxAfterRebate()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 84_000m,
            EpfEmployee = 9_240m,
            SocsoEmployee = 300m,
            PcbAmount = 0m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        // Use a very large zakat — it should be capped at tax after rebate
        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 0m, 999_999m).Value;

        // TaxPayable should be 0 minus PCB (0) = 0 or negative, not a huge negative
        Assert.True(draft.TaxPayable >= -draft.Section110Credits,
            "Zakat should be limited to tax-after-rebate, not create artificial deficit");
    }

    // 26. Donations exceeding 10% of aggregate income are capped
    [Fact]
    public void FieldMapper_DonationsCappedAt10Percent()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 100_000m,
            EpfEmployee = 5_000m,
            SocsoEmployee = 300m,
            PcbAmount = 0m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        // Donate RM20,000 when aggregate = RM100,000 → should cap at RM10,000 (10%)
        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 20_000m).Value;

        Assert.Equal(10_000m, draft.ApprovedDonations);
    }

    // 27. Donations at exactly 10% of aggregate income pass through
    [Fact]
    public void FieldMapper_DonationsAtExact10Percent()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 100_000m,
            EpfEmployee = 5_000m,
            SocsoEmployee = 300m,
            PcbAmount = 0m,
            AssessmentYear = 2024
        };

        var reliefs = _reliefCalculator.CalculateFromEA(ea);
        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 10_000m).Value;

        Assert.Equal(10_000m, draft.ApprovedDonations);
    }

    // 28. ConcurrentDictionary safety — concurrent access to FormService drafts
    [Fact]
    public void FormService_ConcurrentDictionary_Safety()
    {
        // Verify the static field is ConcurrentDictionary (compile-time check via type reflection)
        var field = typeof(FormService)
            .GetField("_drafts", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(field);
        Assert.True(field.FieldType.Name.Contains("ConcurrentDictionary"),
            $"Expected ConcurrentDictionary but got {field.FieldType.Name}");
    }

    // 21. Relief section has caps applied in the draft
    [Fact]
    public void FieldMapper_Reliefs_ToCapped()
    {
        var ea = new ExtractedEAForm
        {
            GrossSalary = 100_000m,
            EpfEmployee = 12_000m,  // Will be capped to 7,000
            SocsoEmployee = 500m,   // Will be capped to 350
            PcbAmount = 8_000m,
            AssessmentYear = 2024
        };

        var reliefs = new ReliefSection
        {
            Individual = 9_000m,
            EpfAndInsurance = 12_000m,  // Should be capped to 7,000
            SocsoEis = 500m,            // Should be capped to 350
            Lifestyle = 5_000m          // Should be capped to 2,500
        };

        var draft = _fieldMapper.MapEAToEBE(ea, reliefs, 0m).Value;

        Assert.Equal(7_000m, draft.Reliefs.EpfAndInsurance);
        Assert.Equal(350m, draft.Reliefs.SocsoEis);
        Assert.Equal(2_500m, draft.Reliefs.Lifestyle);
    }
}
