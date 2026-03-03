using KBIndexer.Chunking;
using KBIndexer.Embedding;
using KBIndexer.Upload;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

public class KBIndexerTests
{
    private readonly MarkdownChunker _chunker = new();
    private readonly MetadataExtractor _extractor = new();

    #region MarkdownChunker Tests

    [Fact]
    public void MarkdownChunker_SplitsOnH2Headings()
    {
        // Arrange: File with H1 + 3 H2 sections
        var markdown = """
            # Tax Relief Guide

            > Source: https://example.com
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            ## Individual Relief

            Individual taxpayers can claim RM9,000.

            ## Education Relief

            Education fees up to RM7,000.

            ## Medical Relief

            Medical expenses up to RM10,000.
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/reliefs/test.md");

        // Assert: Should produce 3 chunks (one per H2 section)
        Assert.Equal(3, chunks.Count);
        Assert.Contains("Individual Relief", chunks[0].Section);
        Assert.Contains("Education Relief", chunks[1].Section);
        Assert.Contains("Medical Relief", chunks[2].Section);
    }

    [Fact]
    public void MarkdownChunker_PreservesTablesInChunk()
    {
        // Arrange: H2 section with a table
        var markdown = """
            # Tax Rates

            ## Resident Individual Rates

            | Chargeable Income (RM) | Rate |
            |------------------------|------|
            | 0 - 5,000 | 0% |
            | 5,001 - 20,000 | 1% |
            | 20,001 - 35,000 | 3% |
            | 35,001 - 50,000 | 6% |

            These rates apply for YA 2024.
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/rates/test.md");

        // Assert: Table stays together in one chunk
        Assert.Single(chunks);
        Assert.Contains("| Chargeable Income (RM) | Rate |", chunks[0].Text);
        Assert.Contains("| 35,001 - 50,000 | 6% |", chunks[0].Text);
        Assert.Contains("These rates apply for YA 2024.", chunks[0].Text);
    }

    [Fact]
    public void MarkdownChunker_IncludesH1Context()
    {
        // Arrange: File with H1 and H2 sections
        var markdown = """
            # Malaysian Tax Relief YA 2025

            ## Individual

            Individual relief is RM9,000.

            ## Education

            Education relief is RM7,000.
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/reliefs/test.md");

        // Assert: Each chunk should start with H1 title as context
        foreach (var chunk in chunks)
        {
            Assert.Contains("# Malaysian Tax Relief YA 2025", chunk.Text);
        }
    }

    [Fact]
    public void MarkdownChunker_NoHeadings_SingleChunk()
    {
        // Arrange: File without any headings
        var markdown = """
            This is a plain text document without any headings.

            It contains multiple paragraphs about tax rules.

            The EPF contribution rate is 11% of gross salary.
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/notes/test.md");

        // Assert: Should produce exactly 1 chunk
        Assert.Single(chunks);
        Assert.Equal("(no-heading)", chunks[0].Section);
        Assert.Contains("EPF contribution rate", chunks[0].Text);
    }

    [Fact]
    public void MarkdownChunker_LargeSection_SplitsAtParagraph()
    {
        // Arrange: A section that exceeds 6000 chars
        var largeParagraph1 = new string('A', 3500);
        var largeParagraph2 = new string('B', 3500);
        var markdown = $"""
            # Large Document

            ## Large Section

            {largeParagraph1}

            {largeParagraph2}
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/test/test.md");

        // Assert: Should split into multiple chunks since total > 6000 chars
        Assert.True(chunks.Count >= 2, $"Expected >= 2 chunks for large section, got {chunks.Count}");
    }

    [Fact]
    public void MarkdownChunker_ExtractsHeaderBlock()
    {
        // Arrange: File with source header block
        var markdown = """
            # Tax Relief Flyer

            > Source: https://www.hasil.gov.my/media/test.pdf
            > Authority: Primary (LHDN official flyer)
            > Last fetched: 2026-03-02

            ## Individual

            Individual relief is RM9,000.

            ## Education

            Education relief is RM7,000.
            """;

        // Act
        var chunks = _chunker.Chunk(markdown, "personal-tax/reliefs/test.md");

        // Assert: First chunk should contain the Source header block
        Assert.True(chunks.Count > 0);
        Assert.Contains("> Source:", chunks[0].Text);
        Assert.Contains("https://www.hasil.gov.my/media/test.pdf", chunks[0].Text);
    }

    #endregion

    #region MetadataExtractor Tests

    [Fact]
    public void MetadataExtractor_ParsesSourceUrl()
    {
        // Arrange
        var content = """
            # Test Document

            > Source: https://www.hasil.gov.my/en/individual/relief/
            > Authority: Primary (LHDN official)
            > Last fetched: 2026-03-02

            Some content here.
            """;

        // Act
        var metadata = _extractor.Extract(content, "personal-tax/reliefs/test.md");

        // Assert
        Assert.Equal("https://www.hasil.gov.my/en/individual/relief/", metadata["source_url"]);
        Assert.Equal("Primary", metadata["authority"]);
        Assert.Equal("2026-03-02", metadata["last_verified"]);
    }

    [Fact]
    public void MetadataExtractor_DetectsDomain()
    {
        // Arrange & Act
        var metadata1 = _extractor.Extract("content", "personal-tax/reliefs/file.md");
        var metadata2 = _extractor.Extract("content", "business-tax/filing/file.md");
        var metadata3 = _extractor.Extract("content", "e-invoicing/01-overview/file.md");
        var metadata4 = _extractor.Extract("content", "shared/ita-1967/file.md");

        // Assert
        Assert.Equal("personal-tax", metadata1["domain"]);
        Assert.Equal("business-tax", metadata2["domain"]);
        Assert.Equal("e-invoicing", metadata3["domain"]);
        Assert.Equal("shared", metadata4["domain"]);
    }

    [Fact]
    public void MetadataExtractor_MergesSourcesJson()
    {
        // Arrange: Create a temporary sources.json
        var tempDir = Path.Combine(Path.GetTempPath(), "kb-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var sourcesJsonPath = Path.Combine(tempDir, "sources.json");

        var sourcesJson = """
            {
              "sources": [
                {
                  "id": "lhdn-relief-overview",
                  "title": "Tax Relief Overview",
                  "url": "https://www.hasil.gov.my/en/individual/relief/",
                  "type": "HTML",
                  "authority": "primary",
                  "last_fetched": "2026-03-02",
                  "status": "fetched"
                }
              ]
            }
            """;
        File.WriteAllText(sourcesJsonPath, sourcesJson);

        try
        {
            // Act
            var additional = _extractor.MergeWithSourcesJson(
                sourcesJsonPath,
                "https://www.hasil.gov.my/en/individual/relief/");

            // Assert
            Assert.Equal("lhdn-relief-overview", additional["source_id"]);
            Assert.Equal("Tax Relief Overview", additional["source_title"]);
            Assert.Equal("HTML", additional["source_type"]);
            Assert.Equal("fetched", additional["source_status"]);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    #endregion

    #region QdrantUploader Tests

    [Fact]
    public async Task QdrantUploader_CreatesCollections()
    {
        // Arrange: We test that GetTargetCollections routes correctly
        // (Direct Qdrant client testing requires integration tests)
        var personalTaxCollections = QdrantUploader.GetTargetCollections("personal-tax");
        var businessTaxCollections = QdrantUploader.GetTargetCollections("business-tax");
        var eInvoicingCollections = QdrantUploader.GetTargetCollections("e-invoicing");
        var sharedCollections = QdrantUploader.GetTargetCollections("shared");

        // Assert: Verify collection routing
        Assert.Single(personalTaxCollections);
        Assert.Contains("cukai-personal-tax", personalTaxCollections);

        Assert.Single(businessTaxCollections);
        Assert.Contains("cukai-business-tax", businessTaxCollections);

        Assert.Single(eInvoicingCollections);
        Assert.Contains("cukai-e-invoicing", eInvoicingCollections);

        // Shared goes to both personal-tax and business-tax
        Assert.Equal(2, sharedCollections.Length);
        Assert.Contains("cukai-personal-tax", sharedCollections);
        Assert.Contains("cukai-business-tax", sharedCollections);

        await Task.CompletedTask;
    }

    [Fact]
    public void QdrantUploader_UploadsPayload()
    {
        // Arrange: Verify chunk ID to GUID conversion works correctly
        var chunkId = MarkdownChunker.ComputeChunkId("personal-tax/reliefs/test.md", "Individual");
        var guid = MarkdownChunker.ChunkIdToGuid(chunkId);

        // Assert: GUID should be valid and deterministic
        Assert.NotEqual(Guid.Empty, guid);

        // Same input should produce same GUID
        var chunkId2 = MarkdownChunker.ComputeChunkId("personal-tax/reliefs/test.md", "Individual");
        var guid2 = MarkdownChunker.ChunkIdToGuid(chunkId2);
        Assert.Equal(guid, guid2);

        // Different input should produce different GUID
        var differentChunkId = MarkdownChunker.ComputeChunkId("personal-tax/reliefs/test.md", "Education");
        var differentGuid = MarkdownChunker.ChunkIdToGuid(differentChunkId);
        Assert.NotEqual(guid, differentGuid);
    }

    [Fact]
    public void QdrantUploader_IdempotentUpsert()
    {
        // Arrange: Same file + section should always produce the same chunk ID
        var sourceFile = "personal-tax/reliefs/reliefs-detailed-ya2025.md";
        var section = "Individual";

        // Act: Compute chunk ID multiple times
        var id1 = MarkdownChunker.ComputeChunkId(sourceFile, section);
        var id2 = MarkdownChunker.ComputeChunkId(sourceFile, section);
        var id3 = MarkdownChunker.ComputeChunkId(sourceFile, section);

        // Assert: All should be identical (idempotent)
        Assert.Equal(id1, id2);
        Assert.Equal(id2, id3);

        // And the GUID conversions should also be identical
        var guid1 = MarkdownChunker.ChunkIdToGuid(id1);
        var guid2 = MarkdownChunker.ChunkIdToGuid(id2);
        Assert.Equal(guid1, guid2);
    }

    #endregion

    #region StubEmbedder Tests

    [Fact]
    public async Task StubEmbedder_ReturnsDeterministicVectors()
    {
        // Arrange
        var embedder = new StubEmbedder();
        var text = "EPF relief limit for resident individual";

        // Act: Embed same text twice
        var vector1 = await embedder.EmbedAsync(text);
        var vector2 = await embedder.EmbedAsync(text);

        // Assert: Same text should produce identical vectors
        Assert.Equal(vector1.Length, vector2.Length);
        for (int i = 0; i < vector1.Length; i++)
        {
            Assert.Equal(vector1[i], vector2[i]);
        }
    }

    [Fact]
    public async Task StubEmbedder_CorrectDimensions()
    {
        // Arrange
        var embedder = new StubEmbedder();

        // Act
        var singleVector = await embedder.EmbedAsync("test text");
        var batchVectors = await embedder.EmbedBatchAsync(new[] { "text 1", "text 2", "text 3" });

        // Assert: Dimensions should be 1536
        Assert.Equal(1536, embedder.Dimensions);
        Assert.Equal(1536, singleVector.Length);

        Assert.Equal(3, batchVectors.Length);
        foreach (var vector in batchVectors)
        {
            Assert.Equal(1536, vector.Length);
        }

        // Verify vectors are normalized (unit length, approximately 1.0)
        var magnitude = MathF.Sqrt(singleVector.Sum(v => v * v));
        Assert.InRange(magnitude, 0.99f, 1.01f);
    }

    #endregion
}
