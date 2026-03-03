namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Interface for embedding text into vector representations.
/// Separate from the KB indexer's embedding service — this is used by the RAG engine at query time.
/// </summary>
public interface IEmbeddingService
{
    /// <summary>
    /// Embeds a single text string into a vector.
    /// </summary>
    /// <param name="text">The text to embed.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The embedding vector as a float array.</returns>
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);

    /// <summary>
    /// The number of dimensions in the embedding vectors.
    /// </summary>
    int Dimensions { get; }
}
