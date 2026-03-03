using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.Modules.PersonalTax.Services;

public class DraftReviewService
{
    public List<FieldExplanation> GenerateReview(EBEFormDraft draft, string language)
    {
        bool isBM = string.Equals(language, "BM", StringComparison.OrdinalIgnoreCase);
        var explanations = new List<FieldExplanation>();

        explanations.Add(new FieldExplanation(
            "B1 - Employment Income",
            draft.EmploymentIncome,
            "EA Form (Gross Salary)",
            isBM
                ? "Pendapatan penggajian kasar daripada Borang EA. Ini termasuk gaji, bonus, elaun bercukai, dan manfaat berupa barangan (BIK)."
                : "Gross employment income from EA Form. This includes salary, bonus, taxable allowances, and benefits-in-kind (BIK)."));

        explanations.Add(new FieldExplanation(
            "B2-B4 - Other Income",
            draft.OtherIncome,
            "User Input",
            isBM
                ? "Pendapatan lain seperti dividen, faedah, dan sewa. Sila masukkan jika berkenaan."
                : "Other income such as dividends, interest, and rental. Please enter if applicable."));

        explanations.Add(new FieldExplanation(
            "B5 - Aggregate Income",
            draft.AggregateIncome,
            "Computed",
            isBM
                ? "Jumlah keseluruhan pendapatan (B1 + B2-B4)."
                : "Total of all income sources (B1 + B2-B4)."));

        explanations.Add(new FieldExplanation(
            "F - Approved Donations",
            draft.ApprovedDonations,
            "User Input",
            isBM
                ? "Sumbangan/hadiah kepada institusi yang diluluskan di bawah Seksyen 44(6) ACP 1967. Resit diperlukan."
                : "Gifts/contributions to approved institutions under Section 44(6) ITA 1967. Receipts required."));

        explanations.Add(new FieldExplanation(
            "G1 - Individual Relief",
            draft.Reliefs.Individual,
            "Automatic",
            isBM
                ? "Pelepasan individu automatik RM9,000 untuk setiap pembayar cukai pemastautin."
                : "Automatic RM9,000 individual relief for every resident taxpayer."));

        if (draft.Reliefs.Spouse > 0)
        {
            explanations.Add(new FieldExplanation(
                "G3 - Spouse/Alimony Relief",
                draft.Reliefs.Spouse,
                "User Input",
                isBM
                    ? "Pelepasan suami/isteri atau nafkah, maksimum RM4,000."
                    : "Spouse or alimony relief, maximum RM4,000."));
        }

        if (draft.Reliefs.EducationFees > 0)
        {
            explanations.Add(new FieldExplanation(
                "G5 - Education Fees (Self)",
                draft.Reliefs.EducationFees,
                "User Input",
                isBM
                    ? "Yuran pendidikan (diri sendiri) di peringkat tertiari, maksimum RM7,000."
                    : "Education fees (self) at tertiary level, maximum RM7,000."));
        }

        if (draft.Reliefs.MedicalParents > 0)
        {
            explanations.Add(new FieldExplanation(
                "G6 - Medical (Parents)",
                draft.Reliefs.MedicalParents,
                "User Input",
                isBM
                    ? "Perbelanjaan perubatan ibu bapa/datuk nenek, maksimum RM8,000."
                    : "Medical expenses for parents/grandparents, maximum RM8,000."));
        }

        if (draft.Reliefs.MedicalSelfSpouseChild > 0)
        {
            explanations.Add(new FieldExplanation(
                "G7 - Medical (Self/Spouse/Child)",
                draft.Reliefs.MedicalSelfSpouseChild,
                "User Input",
                isBM
                    ? "Perbelanjaan perubatan diri/suami/isteri/anak (penyakit serius, kesuburan, vaksinasi), maksimum RM10,000."
                    : "Medical expenses for self/spouse/child (serious illness, fertility, vaccination), maximum RM10,000."));
        }

        if (draft.Reliefs.Lifestyle > 0)
        {
            explanations.Add(new FieldExplanation(
                "G9 - Lifestyle",
                draft.Reliefs.Lifestyle,
                "User Input",
                isBM
                    ? "Pelepasan gaya hidup (buku, komputer, internet, kursus), maksimum RM2,500."
                    : "Lifestyle relief (books, computer, internet, courses), maximum RM2,500."));
        }

        if (draft.Reliefs.Child > 0)
        {
            explanations.Add(new FieldExplanation(
                "G16 - Child Relief",
                draft.Reliefs.Child,
                "User Input",
                isBM
                    ? "Pelepasan anak: RM2,000 setiap anak di bawah 18 tahun/belum berkahwin."
                    : "Child relief: RM2,000 per child under 18/unmarried."));
        }

        explanations.Add(new FieldExplanation(
            "G17 - EPF & Life Insurance",
            draft.Reliefs.EpfAndInsurance,
            "EA Form (EPF Employee)",
            isBM
                ? "Caruman KWSP pekerja + premium insurans hayat, maksimum RM7,000. Diisi dari Borang EA."
                : "Employee EPF contributions + life insurance premiums, maximum RM7,000. Auto-filled from EA Form."));

        if (draft.Reliefs.PRS > 0)
        {
            explanations.Add(new FieldExplanation(
                "G18 - Private Retirement Scheme",
                draft.Reliefs.PRS,
                "User Input",
                isBM
                    ? "Skim Persaraan Swasta & anuiti tertangguh, maksimum RM3,000."
                    : "Private Retirement Scheme & deferred annuity, maximum RM3,000."));
        }

        if (draft.Reliefs.EducationMedicalInsurance > 0)
        {
            explanations.Add(new FieldExplanation(
                "G19 - Education & Medical Insurance",
                draft.Reliefs.EducationMedicalInsurance,
                "User Input",
                isBM
                    ? "Insurans pendidikan & perubatan (diri/suami/isteri/anak), maksimum RM3,000."
                    : "Education & medical insurance (self/spouse/child), maximum RM3,000."));
        }

        explanations.Add(new FieldExplanation(
            "G20 - SOCSO",
            draft.Reliefs.SocsoEis,
            "EA Form (SOCSO Employee)",
            isBM
                ? "Caruman PERKESO pekerja, maksimum RM350. Diisi dari Borang EA."
                : "Employee SOCSO contributions, maximum RM350. Auto-filled from EA Form."));

        explanations.Add(new FieldExplanation(
            "Total Relief",
            draft.TotalRelief,
            "Computed",
            isBM
                ? "Jumlah keseluruhan pelepasan cukai (G1-G22)."
                : "Sum of all tax reliefs (G1-G22)."));

        explanations.Add(new FieldExplanation(
            "Chargeable Income",
            draft.ChargeableIncome,
            "Computed",
            isBM
                ? "Pendapatan bercukai = Pendapatan agregat - Sumbangan - Jumlah pelepasan."
                : "Chargeable income = Aggregate income - Donations - Total relief."));

        explanations.Add(new FieldExplanation(
            "Total Tax",
            draft.TotalTax,
            "Computed",
            isBM
                ? "Cukai dikira menggunakan kadar progresif LHDN (0%-30%)."
                : "Tax computed using LHDN progressive rates (0%-30%)."));

        if (draft.Rebate > 0)
        {
            explanations.Add(new FieldExplanation(
                "Rebate",
                draft.Rebate,
                "Computed",
                isBM
                    ? "Rebat cukai RM400 kerana pendapatan bercukai tidak melebihi RM35,000."
                    : "RM400 tax rebate because chargeable income does not exceed RM35,000."));
        }

        explanations.Add(new FieldExplanation(
            "Section 110 Credits (PCB/MTD)",
            draft.Section110Credits,
            "EA Form (PCB Amount)",
            isBM
                ? "Potongan Cukai Bulanan (PCB) yang telah dipotong oleh majikan sepanjang tahun."
                : "Monthly Tax Deduction (MTD/PCB) already deducted by employer throughout the year."));

        explanations.Add(new FieldExplanation(
            "Tax Payable / (Refund)",
            draft.TaxPayable,
            "Computed",
            draft.TaxPayable < 0
                ? (isBM
                    ? $"Anda layak mendapat bayaran balik RM{Math.Abs(draft.TaxPayable):N2} kerana PCB melebihi cukai sebenar."
                    : $"You are entitled to a refund of RM{Math.Abs(draft.TaxPayable):N2} because PCB exceeds actual tax.")
                : (isBM
                    ? $"Baki cukai yang perlu dibayar: RM{draft.TaxPayable:N2}."
                    : $"Tax balance payable: RM{draft.TaxPayable:N2}.")));

        explanations.Add(new FieldExplanation(
            "Disclaimer",
            0,
            "System",
            isBM
                ? "PENAFIAN: Ini adalah draf yang dijana sebagai alat bantuan pemfailan cukai sahaja. CukaiAI bukan ejen cukai. Sila semak semua nilai dan serahkan sendiri melalui e-Filing LHDN."
                : "DISCLAIMER: This is a draft generated as a tax filing assistance tool only. CukaiAI is not a tax agent. Please review all values and submit via LHDN e-Filing yourself."));

        return explanations;
    }
}

public record FieldExplanation(
    string FieldName,
    decimal Value,
    string Source,
    string Explanation);
