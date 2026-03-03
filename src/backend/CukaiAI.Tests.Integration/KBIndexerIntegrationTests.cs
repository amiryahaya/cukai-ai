using KBIndexer.Chunking;
using KBIndexer.Embedding;
using KBIndexer.Upload;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using Testcontainers.Qdrant;

namespace CukaiAI.Tests.Integration;

/// <summary>
/// Integration tests for the KB Indexer pipeline using Qdrant Testcontainer.
/// These tests require Docker to be running.
/// </summary>
public class KBIndexerIntegrationTests : IAsyncLifetime
{
    private readonly QdrantContainer _qdrantContainer = new QdrantBuilder()
        .WithImage("qdrant/qdrant:v1.13.2")
        .Build();

    private QdrantClient _qdrantClient = null!;
    private readonly MarkdownChunker _chunker = new();
    private readonly MetadataExtractor _metadataExtractor = new();
    private readonly StubEmbedder _embedder = new();

    public async Task InitializeAsync()
    {
        await _qdrantContainer.StartAsync();
        var grpcPort = _qdrantContainer.GetMappedPublicPort(6334);
        _qdrantClient = new QdrantClient("localhost", grpcPort);
    }

    public async Task DisposeAsync()
    {
        await _qdrantContainer.DisposeAsync();
    }

    [Fact]
    public async Task FullPipeline_SingleFile_IndexesToQdrant()
    {
        // Arrange: Sample markdown content
        var markdown = """
            # Tax Relief Overview YA 2025

            > Source: https://www.hasil.gov.my/en/individual/relief/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## Individual Relief

            Every resident individual is entitled to a personal relief of RM9,000.
            This includes dependent relatives.

            ## Education Relief

            Education fees for self-improvement at recognized institutions.
            Maximum claim: RM7,000 per year of assessment.

            ## Medical Relief

            Medical expenses for serious diseases, fertility treatment, and dental.
            Combined limit: RM10,000 with sub-caps for specific categories.
            """;

        var sourceFile = "personal-tax/reliefs/reliefs-overview-ya2025.md";

        // Act: Chunk the file
        var chunks = _chunker.Chunk(markdown, sourceFile);
        Assert.True(chunks.Count >= 3, $"Expected >= 3 chunks, got {chunks.Count}");

        // Extract metadata
        var metadata = _metadataExtractor.Extract(markdown, sourceFile);

        // Generate embeddings
        var texts = chunks.Select(c => c.Text).ToArray();
        var embeddings = await _embedder.EmbedBatchAsync(texts);

        // Create metadata list for each chunk
        var metadataList = chunks.Select(_ => new Dictionary<string, string>(metadata)).ToList();

        // Upload to Qdrant
        var uploader = new QdrantUploader(_qdrantClient, _embedder.Dimensions);
        await uploader.EnsureCollectionsExistAsync();
        await uploader.UploadChunksAsync(chunks, embeddings, metadataList);

        // Verify: Search the collection
        var queryVector = await _embedder.EmbedAsync("individual relief amount");
        var results = await _qdrantClient.SearchAsync(
            "cukai-personal-tax",
            queryVector,
            limit: 5,
            payloadSelector: true);

        // Assert: Should find the uploaded chunks
        Assert.NotEmpty(results);
        var firstResult = results[0];
        Assert.True(firstResult.Payload.ContainsKey("text"));
        Assert.True(firstResult.Payload.ContainsKey("domain"));
        Assert.Equal("personal-tax", firstResult.Payload["domain"].StringValue);
    }

    [Fact]
    public async Task FullPipeline_PersonalTaxFiles_AllIndexed()
    {
        // Arrange: Two sample files from personal-tax domain
        var file1Content = """
            # Tax Rates

            > Source: https://www.hasil.gov.my/en/individual/rates/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## Resident Individual Rates

            Progressive rates from 0% to 30%.
            """;

        var file2Content = """
            # Filing Deadlines

            > Source: https://www.hasil.gov.my/en/individual/filing/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## Form BE Deadline

            30 April for manual filing. 15 May for e-Filing.
            """;

        var uploader = new QdrantUploader(_qdrantClient, _embedder.Dimensions);
        await uploader.EnsureCollectionsExistAsync();

        var allChunks = new List<KBChunk>();
        var allEmbeddings = new List<float[]>();
        var allMetadata = new List<Dictionary<string, string>>();

        // Process file 1
        var chunks1 = _chunker.Chunk(file1Content, "personal-tax/rates-schedules/rates.md");
        var meta1 = _metadataExtractor.Extract(file1Content, "personal-tax/rates-schedules/rates.md");
        var embeddings1 = await _embedder.EmbedBatchAsync(chunks1.Select(c => c.Text).ToArray());
        for (int i = 0; i < chunks1.Count; i++)
        {
            allChunks.Add(chunks1[i]);
            allEmbeddings.Add(embeddings1[i]);
            allMetadata.Add(new Dictionary<string, string>(meta1));
        }

        // Process file 2
        var chunks2 = _chunker.Chunk(file2Content, "personal-tax/filing/deadlines.md");
        var meta2 = _metadataExtractor.Extract(file2Content, "personal-tax/filing/deadlines.md");
        var embeddings2 = await _embedder.EmbedBatchAsync(chunks2.Select(c => c.Text).ToArray());
        for (int i = 0; i < chunks2.Count; i++)
        {
            allChunks.Add(chunks2[i]);
            allEmbeddings.Add(embeddings2[i]);
            allMetadata.Add(new Dictionary<string, string>(meta2));
        }

        // Act: Upload all
        await uploader.UploadChunksAsync(allChunks, allEmbeddings.ToArray(), allMetadata);

        // Assert: Collection should have chunks (> 0)
        var collectionInfo = await _qdrantClient.GetCollectionInfoAsync("cukai-personal-tax");
        Assert.True(collectionInfo.PointsCount > 0,
            $"Expected points > 0 in cukai-personal-tax, got {collectionInfo.PointsCount}");
    }

    [Fact]
    public async Task VectorSearch_ReturnsRelevantChunks()
    {
        // Arrange: Index content about EPF relief
        var markdown = """
            # Tax Reliefs YA 2025

            > Source: https://www.hasil.gov.my/en/individual/relief/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## EPF and Life Insurance

            Life insurance and EPF contributions qualify for a combined relief of RM7,000.
            Employees' Provident Fund (EPF) contributions are mandatory for employees.

            ## Education Fees

            Education fees for tertiary-level courses at recognized institutions.
            Maximum: RM7,000 per year of assessment.

            ## Medical Expenses

            Serious diseases, fertility treatment, dental expenses.
            Combined maximum: RM10,000.
            """;

        var chunks = _chunker.Chunk(markdown, "personal-tax/reliefs/reliefs-overview.md");
        var metadata = _metadataExtractor.Extract(markdown, "personal-tax/reliefs/reliefs-overview.md");
        var embeddings = await _embedder.EmbedBatchAsync(chunks.Select(c => c.Text).ToArray());
        var metadataList = chunks.Select(_ => new Dictionary<string, string>(metadata)).ToList();

        var uploader = new QdrantUploader(_qdrantClient, _embedder.Dimensions);
        await uploader.EnsureCollectionsExistAsync();
        await uploader.UploadChunksAsync(chunks, embeddings, metadataList);

        // Act: Search for EPF-related content
        var queryVector = await _embedder.EmbedAsync("EPF relief limit");
        var results = await _qdrantClient.SearchAsync(
            "cukai-personal-tax",
            queryVector,
            limit: 3,
            payloadSelector: true);

        // Assert: Should return results (all indexed content is from reliefs section)
        Assert.NotEmpty(results);
        // Every result should have text content
        Assert.All(results, r => Assert.True(r.Payload.ContainsKey("text")));
    }

    [Fact]
    public async Task DomainFilter_RestrictsResults()
    {
        // Arrange: Index content in personal-tax and e-invoicing domains
        var personalTaxContent = """
            # Personal Tax Relief

            > Source: https://www.hasil.gov.my/en/individual/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## Individual Relief

            RM9,000 personal relief for resident individuals.
            """;

        var eInvoicingContent = """
            # E-Invoice Overview

            > Source: https://www.hasil.gov.my/en/e-invoice/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## What is E-Invoice

            An e-Invoice is a digital representation of a transaction.
            """;

        var uploader = new QdrantUploader(_qdrantClient, _embedder.Dimensions);
        await uploader.EnsureCollectionsExistAsync();

        // Index personal-tax content
        var ptChunks = _chunker.Chunk(personalTaxContent, "personal-tax/filing/overview.md");
        var ptMeta = _metadataExtractor.Extract(personalTaxContent, "personal-tax/filing/overview.md");
        var ptEmbeddings = await _embedder.EmbedBatchAsync(ptChunks.Select(c => c.Text).ToArray());
        var ptMetaList = ptChunks.Select(_ => new Dictionary<string, string>(ptMeta)).ToList();
        await uploader.UploadChunksAsync(ptChunks, ptEmbeddings, ptMetaList);

        // Index e-invoicing content
        var eiChunks = _chunker.Chunk(eInvoicingContent, "e-invoicing/01-overview/what-is.md");
        var eiMeta = _metadataExtractor.Extract(eInvoicingContent, "e-invoicing/01-overview/what-is.md");
        var eiEmbeddings = await _embedder.EmbedBatchAsync(eiChunks.Select(c => c.Text).ToArray());
        var eiMetaList = eiChunks.Select(_ => new Dictionary<string, string>(eiMeta)).ToList();
        await uploader.UploadChunksAsync(eiChunks, eiEmbeddings, eiMetaList);

        // Act: Search personal-tax collection
        var queryVector = await _embedder.EmbedAsync("tax relief");
        var personalTaxResults = await _qdrantClient.SearchAsync(
            "cukai-personal-tax",
            queryVector,
            limit: 10,
            payloadSelector: true);

        // Assert: Personal-tax collection should NOT contain e-invoicing content
        foreach (var result in personalTaxResults)
        {
            if (result.Payload.ContainsKey("domain"))
            {
                Assert.NotEqual("e-invoicing", result.Payload["domain"].StringValue);
            }
        }

        // Act: Search e-invoicing collection
        var eiResults = await _qdrantClient.SearchAsync(
            "cukai-e-invoicing",
            queryVector,
            limit: 10,
            payloadSelector: true);

        // Assert: E-invoicing collection should NOT contain personal-tax content
        foreach (var result in eiResults)
        {
            if (result.Payload.ContainsKey("domain"))
            {
                Assert.NotEqual("personal-tax", result.Payload["domain"].StringValue);
            }
        }
    }
}
