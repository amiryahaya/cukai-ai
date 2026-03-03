using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CukaiAI.Infrastructure.Export;

/// <summary>
/// Generates PDF exports of e-BE form drafts using QuestPDF.
/// PDFs include a "DRAFT — NOT FOR SUBMISSION" watermark, all form sections,
/// computation trail, and bilingual disclaimers.
/// </summary>
public class PdfExportService : IPdfExportService
{
    /// <summary>
    /// Generates a PDF of the e-BE form draft.
    /// </summary>
    public byte[] GenerateEBEDraft(EBEFormDraft draft, string language)
    {
        bool isBM = string.Equals(language, "BM", StringComparison.OrdinalIgnoreCase);

        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(40);
                page.MarginVertical(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => ComposeHeader(c, draft, isBM));
                page.Content().Element(c => ComposeContent(c, draft, isBM));
                page.Footer().Element(c => ComposeFooter(c, isBM));
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeHeader(IContainer container, EBEFormDraft draft, bool isBM)
    {
        container.Column(col =>
        {
            // Draft watermark
            col.Item().Background(Colors.Red.Lighten4).Padding(8).Row(row =>
            {
                row.RelativeItem().AlignCenter().Text(text =>
                {
                    text.Span(isBM
                        ? "DRAF — BUKAN UNTUK PENYERAHAN"
                        : "DRAFT — NOT FOR SUBMISSION").Bold().FontSize(14).FontColor(Colors.Red.Darken2);
                });
            });

            col.Item().PaddingVertical(8).Row(row =>
            {
                row.RelativeItem().Column(inner =>
                {
                    inner.Item().Text(isBM
                        ? "Borang e-BE (Draf) — CukaiAI"
                        : "e-BE Form (Draft) — CukaiAI").Bold().FontSize(16);

                    inner.Item().Text(isBM
                        ? $"Tahun Taksiran: {draft.AssessmentYear}"
                        : $"Assessment Year: {draft.AssessmentYear}").FontSize(11);

                    inner.Item().Text(isBM
                        ? $"Dijana: {draft.GeneratedAt:dd/MM/yyyy HH:mm}"
                        : $"Generated: {draft.GeneratedAt:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
                });
            });

            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
        });
    }

    private static void ComposeContent(IContainer container, EBEFormDraft draft, bool isBM)
    {
        container.PaddingVertical(10).Column(col =>
        {
            // Section B: Income
            col.Item().Element(c => ComposeSectionHeader(c,
                isBM ? "Bahagian B — Pendapatan" : "Section B — Income"));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "B1 - Pendapatan Penggajian" : "B1 - Employment Income",
                draft.EmploymentIncome));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "B2-B4 - Pendapatan Lain" : "B2-B4 - Other Income",
                draft.OtherIncome));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "B5 - Pendapatan Agregat" : "B5 - Aggregate Income",
                draft.AggregateIncome, true));

            col.Item().PaddingVertical(5);

            // Section F: Donations
            col.Item().Element(c => ComposeSectionHeader(c,
                isBM ? "Bahagian F — Sumbangan/Hadiah" : "Section F — Donations/Gifts"));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "F - Sumbangan Diluluskan" : "F - Approved Donations",
                draft.ApprovedDonations));

            col.Item().PaddingVertical(5);

            // Section G: Reliefs
            col.Item().Element(c => ComposeSectionHeader(c,
                isBM ? "Bahagian G — Pelepasan" : "Section G — Reliefs"));

            ComposeReliefRows(col, draft.Reliefs, isBM);

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Jumlah Pelepasan" : "Total Relief",
                draft.TotalRelief, true));

            col.Item().PaddingVertical(5);

            // Section H-L: Computation
            col.Item().Element(c => ComposeSectionHeader(c,
                isBM ? "Bahagian H-L — Pengiraan Cukai" : "Section H-L — Tax Computation"));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Pendapatan Bercukai" : "Chargeable Income",
                draft.ChargeableIncome));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Cukai atas Kurungan Pertama" : "Tax on First Bracket",
                draft.TaxOnFirstBracket));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Cukai atas Baki" : "Tax on Remainder",
                draft.TaxOnRemainder));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Jumlah Cukai" : "Total Tax",
                draft.TotalTax, true));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Rebat" : "Rebate",
                draft.Rebate));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Zakat/Fitrah" : "Zakat/Fitrah",
                draft.ZakatFitrah));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Cukai Selepas Rebat" : "Tax After Rebate",
                draft.TaxAfterRebate));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Kredit Seksyen 110 (PCB/MTD)" : "Section 110 Credits (PCB/MTD)",
                draft.Section110Credits));

            col.Item().Element(c => ComposeRow(c,
                isBM ? "Cukai Kena Bayar / (Bayaran Balik)" : "Tax Payable / (Refund)",
                draft.TaxPayable, true));

            col.Item().PaddingVertical(10);

            // Computation Trail
            if (draft.ComputationTrail.Count > 0)
            {
                col.Item().Element(c => ComposeSectionHeader(c,
                    isBM ? "Jejak Pengiraan" : "Computation Trail"));

                foreach (var step in draft.ComputationTrail)
                {
                    col.Item().Padding(2).Row(row =>
                    {
                        row.RelativeItem(3).Text($"{step.Step}: {step.Description}").FontSize(9);
                        row.RelativeItem(2).Text(step.Formula).FontSize(9).FontColor(Colors.Grey.Darken1);
                        row.ConstantItem(80).AlignRight().Text($"RM {step.Amount:N2}").FontSize(9);
                    });
                }
            }

            col.Item().PaddingVertical(10);

            // Disclaimer
            col.Item().Background(Colors.Yellow.Lighten4).Padding(10).Column(disc =>
            {
                disc.Item().Text(isBM ? "PENAFIAN" : "DISCLAIMER")
                    .Bold().FontSize(10).FontColor(Colors.Red.Darken2);

                disc.Item().PaddingTop(4).Text(isBM
                    ? "Ini adalah draf yang dijana oleh CukaiAI sebagai alat bantuan pemfailan cukai sahaja. CukaiAI BUKAN ejen cukai berlesen di bawah Seksyen 153 Akta Cukai Pendapatan 1967. Sila semak semua nilai dengan teliti dan serahkan sendiri melalui e-Filing LHDN di https://ez.hasil.gov.my."
                    : "This is a draft generated by CukaiAI as a tax filing assistance tool only. CukaiAI is NOT a licensed tax agent under Section 153 of the Income Tax Act 1967. Please review all values carefully and submit via LHDN e-Filing at https://ez.hasil.gov.my yourself.")
                    .FontSize(8);
            });
        });
    }

    private static void ComposeReliefRows(ColumnDescriptor col, ReliefSection r, bool isBM)
    {
        var reliefs = new (string labelEN, string labelBM, decimal value)[]
        {
            ("G1 - Individual", "G1 - Individu", r.Individual),
            ("G2 - Disabled Individual", "G2 - Individu OKU", r.DisabledIndividual),
            ("G3 - Spouse/Alimony", "G3 - Suami/Isteri/Nafkah", r.Spouse),
            ("G4 - Disabled Spouse", "G4 - Suami/Isteri OKU", r.DisabledSpouse),
            ("G5 - Education Fees (Self)", "G5 - Yuran Pendidikan (Sendiri)", r.EducationFees),
            ("G6 - Medical (Parents)", "G6 - Perubatan (Ibu Bapa)", r.MedicalParents),
            ("G7 - Medical (Self/Spouse/Child)", "G7 - Perubatan (Sendiri/Pasangan/Anak)", r.MedicalSelfSpouseChild),
            ("G8 - Disabled Equipment", "G8 - Peralatan OKU", r.DisabledEquipment),
            ("G9 - Lifestyle", "G9 - Gaya Hidup", r.Lifestyle),
            ("G10 - Lifestyle (Sports)", "G10 - Gaya Hidup (Sukan)", r.LifestyleSports),
            ("G11 - Breastfeeding", "G11 - Penyusuan Ibu", r.Breastfeeding),
            ("G12 - Childcare/Preschool", "G12 - Jagaan Anak/Pra-Sekolah", r.ChildcarePreschool),
            ("G13 - SSPN", "G13 - SSPN", r.SSPN),
            ("G14 - Housing Loan Interest", "G14 - Faedah Pinjaman Perumahan", r.HousingLoanInterest),
            ("G15 - EV Charging Facilities", "G15 - Kemudahan Cas EV", r.EVChargingFacilities),
            ("G16 - Child", "G16 - Anak", r.Child),
            ("G17 - EPF & Life Insurance", "G17 - KWSP & Insurans Hayat", r.EpfAndInsurance),
            ("G18 - Private Retirement Scheme", "G18 - Skim Persaraan Swasta", r.PRS),
            ("G19 - Education & Medical Insurance", "G19 - Insurans Pendidikan & Perubatan", r.EducationMedicalInsurance),
            ("G20 - SOCSO/EIS", "G20 - PERKESO/SIP", r.SocsoEis),
            ("G21 - Domestic Travel", "G21 - Pelancongan Domestik", r.DomesticTravelExpenses),
            ("G22 - Electric Vehicle", "G22 - Kenderaan Elektrik", r.ElectricVehicle)
        };

        foreach (var (labelEN, labelBM, value) in reliefs)
        {
            if (value > 0)
            {
                col.Item().Element(c => ComposeRow(c, isBM ? labelBM : labelEN, value));
            }
        }
    }

    private static void ComposeSectionHeader(IContainer container, string title)
    {
        container.PaddingTop(8).PaddingBottom(4).Text(title).Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
    }

    private static void ComposeRow(IContainer container, string label, decimal value, bool isBold = false)
    {
        container.Padding(2).Row(row =>
        {
            row.RelativeItem().Text(text =>
            {
                var span = text.Span(label);
                if (isBold) span.Bold();
            });
            row.ConstantItem(100).AlignRight().Text(text =>
            {
                var span = text.Span($"RM {value:N2}");
                if (isBold) span.Bold();
            });
        });
    }

    private static void ComposeFooter(IContainer container, bool isBM)
    {
        container.Column(col =>
        {
            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(isBM
                    ? "Dijana oleh CukaiAI — Alat Bantuan Pemfailan Cukai"
                    : "Generated by CukaiAI — Tax Filing Assistance Tool")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);

                row.ConstantItem(80).AlignRight().Text(text =>
                {
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(" / ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        });
    }
}
