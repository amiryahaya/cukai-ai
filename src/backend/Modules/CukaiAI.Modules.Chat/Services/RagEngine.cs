using CukaiAI.Modules.Chat.DTOs;
using CukaiAI.Modules.Chat.Rag;
using CukaiAI.SharedKernel.Interfaces;
using Microsoft.Extensions.Logging;

namespace CukaiAI.Modules.Chat.Services;

public class RagEngine
{
    private readonly IVectorStore _vectorStore;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILlmService _llmService;
    private readonly ILogger<RagEngine> _logger;

    private const int TopKPerCollection = 5;
    private const float MinScoreThreshold = 0.0f;

    public RagEngine(
        IVectorStore vectorStore,
        IEmbeddingService embeddingService,
        ILlmService llmService,
        ILogger<RagEngine> logger)
    {
        _vectorStore = vectorStore;
        _embeddingService = embeddingService;
        _llmService = llmService;
        _logger = logger;
    }

    public async Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken ct = default)
    {
        var language = request.Language ?? "EN";

        _logger.LogDebug("RAG query: {Question} (domain={Domain}, lang={Language})",
            request.Question.Length > 50 ? request.Question[..50] + "..." : request.Question,
            request.Domain ?? "auto", language);

        var collections = DomainClassifier.Classify(request.Question, request.Domain);
        _logger.LogDebug("Classified into collections: {Collections}", string.Join(", ", collections));

        var queryVector = await _embeddingService.EmbedAsync(request.Question, ct);

        var allResults = new List<VectorSearchResult>();
        foreach (var collection in collections)
        {
            try
            {
                var results = await _vectorStore.SearchAsync(queryVector, collection, TopKPerCollection, ct: ct);
                allResults.AddRange(results);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Vector search failed for collection {Collection}, skipping", collection);
            }
        }

        var topResults = allResults
            .Where(r => r.Score > MinScoreThreshold)
            .OrderByDescending(r => r.Score)
            .Take(TopKPerCollection * 2)
            .ToList();

        _logger.LogDebug("Found {Count} chunks across {CollectionCount} collections",
            topResults.Count, collections.Count);

        if (topResults.Count == 0)
        {
            var noContextMessage = language.ToUpperInvariant() == "BM"
                ? "Maaf, saya tidak mempunyai maklumat yang mencukupi untuk menjawab soalan anda. Sila cuba soalan yang lebih spesifik mengenai cukai pendapatan Malaysia, cukai perniagaan, atau e-invois."
                : "I'm sorry, I don't have enough information to answer your question. Please try asking a more specific question about Malaysian income tax, business tax, or e-invoicing.";

            var disclaimer = PromptBuilder.GetDisclaimer(language);
            return new ChatResponse(
                $"{noContextMessage}\n\n[Confidence: low]\n\n{disclaimer}",
                [],
                "low",
                disclaimer);
        }

        var systemPrompt = PromptBuilder.BuildSystemPrompt(topResults, language);

        var sanitizedQuestion = PromptBuilder.SanitizeUserInput(request.Question);
        var llmRequest = new LlmRequest(systemPrompt, sanitizedQuestion);
        var llmResponse = await _llmService.GenerateAsync(llmRequest, ct);

        _logger.LogInformation("LLM response: {InputTokens} input tokens, {OutputTokens} output tokens",
            llmResponse.InputTokens, llmResponse.OutputTokens);

        var chatResponse = ResponseParser.Parse(llmResponse.Content, language);

        return chatResponse;
    }
}
