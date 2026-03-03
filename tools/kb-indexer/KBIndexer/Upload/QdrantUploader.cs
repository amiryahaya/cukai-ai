using KBIndexer.Chunking;
using KBIndexer.Embedding;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace KBIndexer.Upload;

/// <summary>
/// Uploads chunks with embeddings to Qdrant vector database.
/// Creates 3 collections mapping to the RAG retrieval strategy:
///   - cukai-personal-tax: personal-tax + shared domain chunks
///   - cukai-business-tax: business-tax + shared domain chunks
///   - cukai-e-invoicing: e-invoicing domain chunks only
/// </summary>
public class QdrantUploader
{
    private readonly QdrantClient _client;
    private readonly int _vectorSize;

    /// <summary>
    /// Collection names used for the three RAG domains.
    /// </summary>
    public static readonly string[] CollectionNames =
    [
        "cukai-personal-tax",
        "cukai-business-tax",
        "cukai-e-invoicing"
    ];

    /// <summary>
    /// Maps domain names to the collections they should be uploaded to.
    /// Shared domain goes to both personal-tax and business-tax collections.
    /// </summary>
    private static readonly Dictionary<string, string[]> DomainToCollections = new()
    {
        ["personal-tax"] = ["cukai-personal-tax"],
        ["business-tax"] = ["cukai-business-tax"],
        ["e-invoicing"] = ["cukai-e-invoicing"],
        ["shared"] = ["cukai-personal-tax", "cukai-business-tax"]
    };

    public QdrantUploader(QdrantClient client, int vectorSize)
    {
        _client = client;
        _vectorSize = vectorSize;
    }

    /// <summary>
    /// Ensures all 3 collections exist in Qdrant. Creates them if they don't exist.
    /// Each collection uses Cosine distance.
    /// </summary>
    public async Task EnsureCollectionsExistAsync(CancellationToken ct = default)
    {
        var existingCollections = await _client.ListCollectionsAsync(ct);
        var existingNames = existingCollections.Select(c => c).ToHashSet();

        foreach (var name in CollectionNames)
        {
            if (!existingNames.Contains(name))
            {
                await _client.CreateCollectionAsync(
                    name,
                    new VectorParams
                    {
                        Size = (ulong)_vectorSize,
                        Distance = Distance.Cosine
                    },
                    cancellationToken: ct);

                Console.WriteLine($"Created collection: {name} (vector size: {_vectorSize}, distance: Cosine)");
            }
            else
            {
                Console.WriteLine($"Collection already exists: {name}");
            }
        }
    }

    /// <summary>
    /// Determines which Qdrant collections a chunk should be uploaded to based on its domain.
    /// </summary>
    public static string[] GetTargetCollections(string domain)
    {
        return DomainToCollections.TryGetValue(domain, out var collections)
            ? collections
            : [];
    }

    /// <summary>
    /// Uploads chunks with their embeddings and metadata to the appropriate Qdrant collections.
    /// Uses chunk_id hash converted to UUID for idempotent upsert.
    /// </summary>
    /// <param name="chunks">The chunks to upload.</param>
    /// <param name="embeddings">Embedding vectors corresponding to each chunk.</param>
    /// <param name="metadataList">Metadata dictionaries corresponding to each chunk.</param>
    /// <param name="ct">Cancellation token.</param>
    public async Task UploadChunksAsync(
        List<KBChunk> chunks,
        float[][] embeddings,
        List<Dictionary<string, string>> metadataList,
        CancellationToken ct = default)
    {
        if (chunks.Count != embeddings.Length || chunks.Count != metadataList.Count)
            throw new ArgumentException("Chunks, embeddings, and metadata must have the same count.");

        // Group points by target collection
        var collectionPoints = new Dictionary<string, List<PointStruct>>();
        foreach (var name in CollectionNames)
            collectionPoints[name] = [];

        for (int i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            var embedding = embeddings[i];
            var metadata = metadataList[i];
            var domain = metadata.GetValueOrDefault("domain", "unknown");

            var targetCollections = GetTargetCollections(domain);
            if (targetCollections.Length == 0)
            {
                Console.Error.WriteLine($"Warning: No target collection for domain '{domain}', skipping chunk {chunk.ChunkId}");
                continue;
            }

            var pointId = MarkdownChunker.ChunkIdToGuid(chunk.ChunkId);

            // Build payload
            var payload = new Dictionary<string, Value>
            {
                ["chunk_id"] = chunk.ChunkId,
                ["text"] = chunk.Text,
                ["source_file"] = chunk.SourceFile,
                ["section"] = chunk.Section,
                ["domain"] = domain
            };

            // Add optional metadata fields
            foreach (var kvp in metadata)
            {
                if (!payload.ContainsKey(kvp.Key) && !string.IsNullOrWhiteSpace(kvp.Value))
                {
                    payload[kvp.Key] = kvp.Value;
                }
            }

            var point = new PointStruct
            {
                Id = new PointId { Uuid = pointId.ToString() },
                Vectors = embedding,
                Payload = { }
            };

            foreach (var kvp in payload)
            {
                point.Payload[kvp.Key] = kvp.Value;
            }

            foreach (var collection in targetCollections)
            {
                collectionPoints[collection].Add(point);
            }
        }

        // Upsert to each collection in batches
        foreach (var (collection, points) in collectionPoints)
        {
            if (points.Count == 0)
                continue;

            // Upsert in batches of 100
            const int batchSize = 100;
            for (int i = 0; i < points.Count; i += batchSize)
            {
                var batch = points.Skip(i).Take(batchSize).ToList();
                await _client.UpsertAsync(collection, batch, cancellationToken: ct);
            }

            Console.WriteLine($"Uploaded {points.Count} points to {collection}");
        }
    }
}
