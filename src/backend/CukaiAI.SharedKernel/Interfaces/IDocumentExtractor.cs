using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Extracts structured data from document images.
/// Implementations include Claude Vision (production) and a stub for testing.
/// </summary>
public interface IDocumentExtractor
{
    Task<ExtractedEAForm> ExtractEAFormAsync(Stream documentStream, string contentType, CancellationToken ct = default);
}
