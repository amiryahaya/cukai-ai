namespace KBIndexer.Embedding;

/// <summary>
/// Interface for embedding text into vector representations.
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
    /// Embeds a batch of text strings into vectors.
    /// </summary>
    /// <param name="texts">The texts to embed.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Array of embedding vectors, one per input text.</returns>
    Task<float[][]> EmbedBatchAsync(string[] texts, CancellationToken ct = default);

    /// <summary>
    /// The number of dimensions in the embedding vectors.
    /// </summary>
    int Dimensions { get; }
}
