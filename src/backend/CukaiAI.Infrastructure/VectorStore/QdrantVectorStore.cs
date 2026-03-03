using CukaiAI.SharedKernel.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace CukaiAI.Infrastructure.VectorStore;

/// <summary>
/// Qdrant-based implementation of IVectorStore for RAG vector similarity search.
/// </summary>
public class QdrantVectorStore : IVectorStore
{
    private readonly QdrantClient _client;

    public QdrantVectorStore(QdrantClient client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<List<VectorSearchResult>> SearchAsync(
        float[] queryVector,
        string collection,
        int limit = 5,
        Dictionary<string, string>? filters = null,
        CancellationToken ct = default)
    {
        // Build filter conditions if provided
        Filter? filter = null;
        if (filters != null && filters.Count > 0)
        {
            var conditions = new List<Condition>();
            foreach (var (key, value) in filters)
            {
                conditions.Add(new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = key,
                        Match = new Match { Keyword = value }
                    }
                });
            }

            filter = new Filter();
            filter.Must.AddRange(conditions);
        }

        var searchResult = await _client.SearchAsync(
            collection,
            queryVector,
            filter: filter,
            limit: (ulong)limit,
            payloadSelector: true,
            cancellationToken: ct);

        var results = new List<VectorSearchResult>();

        foreach (var point in searchResult)
        {
            var metadata = new Dictionary<string, string>();
            string chunkId = "";
            string text = "";

            foreach (var (key, value) in point.Payload)
            {
                var stringValue = value.KindCase == Value.KindOneofCase.StringValue
                    ? value.StringValue
                    : value.ToString();

                switch (key)
                {
                    case "chunk_id":
                        chunkId = stringValue;
                        break;
                    case "text":
                        text = stringValue;
                        break;
                    default:
                        metadata[key] = stringValue;
                        break;
                }
            }

            results.Add(new VectorSearchResult(chunkId, text, point.Score, metadata));
        }

        return results;
    }
}
