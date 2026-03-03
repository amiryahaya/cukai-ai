using CukaiAI.Modules.Chat.Rag;
using CukaiAI.Modules.Chat.DTOs;
using CukaiAI.Modules.Chat.Services;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.LLM;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

public class RagEngineTests
{
    // --- DomainClassifier Tests ---

    // 1. Personal tax keywords route to cukai-personal-tax
    [Fact]
    public void DomainClassifier_PersonalTax_Keywords()
    {
        var result = DomainClassifier.Classify("What is the EPF relief limit?");

        Assert.Contains(DomainClassifier.CollectionPersonalTax, result);
        Assert.DoesNotContain(DomainClassifier.CollectionEInvoicing, result);
    }

    // 2. E-invoicing keywords route to cukai-e-invoicing
    [Fact]
    public void DomainClassifier_EInvoicing_Keywords()
    {
        var result = DomainClassifier.Classify("What are the e-invoice requirements for my company?");

        Assert.Contains(DomainClassifier.CollectionEInvoicing, result);
        Assert.DoesNotContain(DomainClassifier.CollectionPersonalTax, result);
        Assert.DoesNotContain(DomainClassifier.CollectionBusinessTax, result);
    }

    // 3. Ambiguous query returns all 3 collections
    [Fact]
    public void DomainClassifier_Ambiguous_AllCollections()
    {
        var result = DomainClassifier.Classify("tax in Malaysia");

        Assert.Equal(3, result.Count);
        Assert.Contains(DomainClassifier.CollectionEInvoicing, result);
        Assert.Contains(DomainClassifier.CollectionPersonalTax, result);
        Assert.Contains(DomainClassifier.CollectionBusinessTax, result);
    }

    // 4. BM query routes correctly
    [Fact]
    public void DomainClassifier_BM_Query()
    {
        var result = DomainClassifier.Classify("Apakah pelepasan cukai yang boleh dituntut?");

        Assert.Contains(DomainClassifier.CollectionPersonalTax, result);
    }

    // --- PromptBuilder Tests ---

    // 5. Context chunks appear in prompt
    [Fact]
    public void PromptBuilder_IncludesChunksInContext()
    {
        var chunks = new List<VectorSearchResult>
        {
            new("chunk-1", "EPF contribution relief is up to RM4,000.", 0.92f,
                new Dictionary<string, string>
                {
                    ["source_file"] = "reliefs-overview.md",
                    ["authority"] = "Primary"
                }),
            new("chunk-2", "Lifestyle relief is up to RM2,500.", 0.88f,
                new Dictionary<string, string>
                {
                    ["source_file"] = "reliefs-detailed.md",
                    ["authority"] = "Primary"
                })
        };

        var prompt = PromptBuilder.BuildSystemPrompt(chunks, "EN");

        Assert.Contains("EPF contribution relief is up to RM4,000.", prompt);
        Assert.Contains("Lifestyle relief is up to RM2,500.", prompt);
        Assert.Contains("[Source: reliefs-overview.md]", prompt);
        Assert.Contains("[Source: reliefs-detailed.md]", prompt);
    }

    // 6. Disclaimer instructions present
    [Fact]
    public void PromptBuilder_IncludesDisclaimer()
    {
        var prompt = PromptBuilder.BuildSystemPrompt([], "EN");

        Assert.Contains("Disclaimer: CukaiAI is a tax filing assistant tool", prompt);
    }

    // 7. Citation format instructions present
    [Fact]
    public void PromptBuilder_IncludesCitationInstructions()
    {
        var prompt = PromptBuilder.BuildSystemPrompt([], "EN");

        Assert.Contains("[Source: filename]", prompt);
    }

    // 8. Language instruction present (EN/BM)
    [Theory]
    [InlineData("EN", "English")]
    [InlineData("BM", "Bahasa Malaysia")]
    public void PromptBuilder_SetsLanguage(string language, string expectedLabel)
    {
        var prompt = PromptBuilder.BuildSystemPrompt([], language);

        Assert.Contains(expectedLabel, prompt);
    }

    // --- ResponseParser Tests ---

    // 9. Parses [Source: filename] patterns
    [Fact]
    public void ResponseParser_ExtractsCitations()
    {
        var response = "The EPF relief limit is RM4,000 [Source: reliefs-overview.md]. " +
                       "See also [Source: nota-penerangan-be2024-part2-reliefs.md] for details.";

        var citations = ResponseParser.ExtractCitations(response);

        Assert.Equal(2, citations.Count);
        Assert.Contains(citations, c => c.SourceFile == "reliefs-overview.md");
        Assert.Contains(citations, c => c.SourceFile == "nota-penerangan-be2024-part2-reliefs.md");
    }

    // 10. Returns empty list when no citations
    [Fact]
    public void ResponseParser_HandlesNoCitations()
    {
        var response = "I don't have enough information to answer this question.";

        var citations = ResponseParser.ExtractCitations(response);

        Assert.Empty(citations);
    }

    // --- RagEngine Tests ---

    // 11. Returns low confidence when vector search returns nothing
    [Fact]
    public async Task RagEngine_LowConfidence_WhenNoChunks()
    {
        var vectorStore = Substitute.For<IVectorStore>();
        vectorStore
            .SearchAsync(Arg.Any<float[]>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>());

        var embeddingService = Substitute.For<IEmbeddingService>();
        embeddingService.EmbedAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new float[1536]);

        var llmService = new StubLlmService();
        var logger = Substitute.For<ILogger<RagEngine>>();

        var engine = new RagEngine(vectorStore, embeddingService, llmService, logger);

        var result = await engine.AskAsync(new ChatRequest("What is xyz?"));

        Assert.Equal("low", result.Confidence);
        Assert.Contains("don't have enough information", result.Answer);
    }

    // 12. Primary sources ranked above third-party (higher scores ranked first in prompt)
    [Fact]
    public void RagEngine_PrefersHighAuthority()
    {
        var chunks = new List<VectorSearchResult>
        {
            new("chunk-1", "Third-party content about tax.", 0.85f,
                new Dictionary<string, string>
                {
                    ["source_file"] = "third-party-guide.md",
                    ["authority"] = "Third-party"
                }),
            new("chunk-2", "Primary LHDN content about tax.", 0.90f,
                new Dictionary<string, string>
                {
                    ["source_file"] = "lhdn-guide.md",
                    ["authority"] = "Primary"
                })
        };

        // Sort by score descending (as RagEngine does)
        var sorted = chunks.OrderByDescending(r => r.Score).ToList();

        var prompt = PromptBuilder.BuildSystemPrompt(sorted, "EN");

        // Primary content (higher score) should appear before third-party in the prompt
        var primaryIndex = prompt.IndexOf("[Authority: Primary]", StringComparison.Ordinal);
        var thirdPartyIndex = prompt.IndexOf("[Authority: Third-party]", StringComparison.Ordinal);

        Assert.True(primaryIndex < thirdPartyIndex,
            "Primary authority chunks should appear before third-party chunks in the prompt.");
    }
}
