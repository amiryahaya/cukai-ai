using System.Security.Cryptography;
using System.Text;

namespace KBIndexer.Embedding;

/// <summary>
/// Returns deterministic fake embeddings for testing purposes.
/// Same text always produces the same vector, allowing unit testing without real API calls.
/// </summary>
public class StubEmbedder : IEmbeddingService
{
    /// <summary>
    /// The number of dimensions in the embedding vectors (matches OpenAI text-embedding-3-small).
    /// </summary>
    public int Dimensions => 1536;

    /// <summary>
    /// Generates a deterministic embedding for the given text using SHA256 hash.
    /// </summary>
    public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(GenerateDeterministicVector(text));
    }

    /// <summary>
    /// Generates deterministic embeddings for a batch of texts.
    /// </summary>
    public Task<float[][]> EmbedBatchAsync(string[] texts, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var results = new float[texts.Length][];
        for (int i = 0; i < texts.Length; i++)
        {
            results[i] = GenerateDeterministicVector(texts[i]);
        }
        return Task.FromResult(results);
    }

    /// <summary>
    /// Generates a deterministic vector from text by repeatedly hashing to fill all dimensions.
    /// The vector is normalized to unit length for cosine similarity.
    /// </summary>
    private float[] GenerateDeterministicVector(string text)
    {
        var vector = new float[Dimensions];
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));

        // Use the hash to seed a deterministic sequence
        // Repeatedly hash to generate enough floats for all dimensions
        int floatsPerHash = hash.Length / sizeof(float); // 32 / 4 = 8 floats per hash
        var currentHash = hash;

        for (int i = 0; i < Dimensions; i++)
        {
            int hashIndex = i % floatsPerHash;
            if (hashIndex == 0 && i > 0)
            {
                // Generate next hash in chain
                currentHash = SHA256.HashData(currentHash);
            }

            // Convert 4 bytes to a float in range [-1, 1]
            int byteOffset = hashIndex * sizeof(float);
            uint bits = BitConverter.ToUInt32(currentHash, byteOffset);
            vector[i] = (bits / (float)uint.MaxValue) * 2f - 1f;
        }

        // Normalize to unit vector for cosine similarity
        float magnitude = 0f;
        for (int i = 0; i < Dimensions; i++)
            magnitude += vector[i] * vector[i];
        magnitude = MathF.Sqrt(magnitude);

        if (magnitude > 0)
        {
            for (int i = 0; i < Dimensions; i++)
                vector[i] /= magnitude;
        }

        return vector;
    }
}
