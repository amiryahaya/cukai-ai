namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Represents a single result from a vector similarity search.
/// </summary>
/// <param name="ChunkId">The unique identifier of the chunk.</param>
/// <param name="Text">The chunk text content.</param>
/// <param name="Score">The similarity score (higher is more similar for cosine).</param>
/// <param name="Metadata">Additional metadata key-value pairs from the chunk payload.</param>
public record VectorSearchResult(
    string ChunkId,
    string Text,
    float Score,
    Dictionary<string, string> Metadata);

/// <summary>
/// Interface for vector store operations used by the RAG engine.
/// </summary>
public interface IVectorStore
{
    /// <summary>
    /// Searches for the most similar vectors in the specified collection.
    /// </summary>
    /// <param name="queryVector">The query embedding vector.</param>
    /// <param name="collection">The Qdrant collection name to search in.</param>
    /// <param name="limit">Maximum number of results to return.</param>
    /// <param name="filters">Optional payload field filters to narrow results.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>List of search results ordered by descending similarity score.</returns>
    Task<List<VectorSearchResult>> SearchAsync(
        float[] queryVector,
        string collection,
        int limit = 5,
        Dictionary<string, string>? filters = null,
        CancellationToken ct = default);
}
