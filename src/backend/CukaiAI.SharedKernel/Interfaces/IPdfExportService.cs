using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Generates PDF exports of tax form drafts for user review.
/// PDFs are watermarked "DRAFT — NOT FOR SUBMISSION" and include disclaimers.
/// </summary>
public interface IPdfExportService
{
    /// <summary>
    /// Generates a PDF of the e-BE form draft with all income, relief, and computation sections.
    /// </summary>
    /// <param name="draft">The e-BE form draft to export.</param>
    /// <param name="language">"EN" for English, "BM" for Bahasa Malaysia.</param>
    /// <returns>PDF file as a byte array.</returns>
    byte[] GenerateEBEDraft(EBEFormDraft draft, string language);
}
