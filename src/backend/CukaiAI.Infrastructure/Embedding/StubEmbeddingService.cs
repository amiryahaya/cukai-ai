using System.Security.Cryptography;
using System.Text;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.Embedding;

/// <summary>
/// Stub embedding service for development and testing.
/// Returns deterministic 1536-dimension vectors based on the SHA256 hash of the input text.
/// Same text always produces the same vector, enabling reproducible tests without real API calls.
/// </summary>
public class StubEmbeddingService : IEmbeddingService
{
    /// <inheritdoc/>
    public int Dimensions => 1536;

    /// <inheritdoc/>
    public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(GenerateDeterministicVector(text));
    }

    /// <summary>
    /// Generates a deterministic vector from text by repeatedly hashing to fill all dimensions.
    /// The vector is normalized to unit length for cosine similarity.
    /// </summary>
    private float[] GenerateDeterministicVector(string text)
    {
        var vector = new float[Dimensions];
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));

        int floatsPerHash = hash.Length / sizeof(float); // 32 / 4 = 8 floats per hash
        var currentHash = hash;

        for (int i = 0; i < Dimensions; i++)
        {
            int hashIndex = i % floatsPerHash;
            if (hashIndex == 0 && i > 0)
            {
                currentHash = SHA256.HashData(currentHash);
            }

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
