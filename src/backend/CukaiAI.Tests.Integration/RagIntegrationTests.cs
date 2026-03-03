using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.Chat.DTOs;
using CukaiAI.Modules.Chat.Services;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Embedding;
using CukaiAI.Infrastructure.LLM;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CukaiAI.Tests.Integration;

public class RagIntegrationTests : IAsyncLifetime
{
    private PostgreSqlContainer _postgres = null!;
    private RedisContainer _redis = null!;
    private DotNet.Testcontainers.Containers.IContainer _qdrant = null!;
    private WebApplicationFactory<Program> _app = null!;
    private HttpClient _client = null!;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InitializeAsync()
    {
        _postgres = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase("cukai_ai_test")
            .WithUsername("test")
            .WithPassword("test")
            .Build();

        _redis = new RedisBuilder("redis:7-alpine").Build();

        _qdrant = new ContainerBuilder("qdrant/qdrant:latest")
            .WithPortBinding(0, 6333)
            .WithPortBinding(0, 6334)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPath("/healthz").ForPort(6333)))
            .Build();

        await Task.WhenAll(
            _postgres.StartAsync(),
            _redis.StartAsync(),
            _qdrant.StartAsync());

        var qdrantGrpcPort = _qdrant.GetMappedPublicPort(6334);

        _app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:PostgreSQL", _postgres.GetConnectionString());
                builder.UseSetting("ConnectionStrings:Redis", _redis.GetConnectionString());
                builder.UseSetting("Qdrant:Host", "localhost");
                builder.UseSetting("Qdrant:Port", qdrantGrpcPort.ToString());
                builder.UseSetting("Jwt:Secret", "CukaiAI-Test-Secret-Key-Min-32-Characters-Long!");
                builder.UseSetting("Jwt:Issuer", "CukaiAI-Test");
                builder.UseSetting("Jwt:Audience", "CukaiAI-Test-Users");
                builder.UseSetting("Security:EncryptionKey", "aPbs83xXdx36CSSYGRY6zuRllsBfkRtYUoAexAgOIz8=");
                // No Claude:ApiKey — will use StubLlmService
            });

        _client = _app.CreateClient();

        // Ensure DB schema is created
        using var scope = _app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CukaiAI.Infrastructure.Data.CukaiDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
        await Task.WhenAll(
            _postgres.DisposeAsync().AsTask(),
            _redis.DisposeAsync().AsTask(),
            _qdrant.DisposeAsync().AsTask());
    }

    private async Task<AuthResponse> RegisterAndAuthenticateAsync(string email = "rag-test@example.com")
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(email, "Password123!", "RAG Test User", "EN"));
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<AuthResponse>(content, JsonOptions)!;

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        // Give PDPA consent (required by ConsentCheckMiddleware)
        await _client.PostAsJsonAsync("/api/consent",
            new { DataCollectionConsent = true, DataProcessingConsent = true, DataStorageConsent = true });

        return auth;
    }

    // 13. Full RAG pipeline: EPF relief question with stub LLM returns citation
    [Fact]
    public async Task FullRag_EPFReliefQuestion_WithCitation()
    {
        // Use RagEngine directly with stubs — no Qdrant search needed since
        // stub LLM returns canned response regardless of context
        var vectorStore = Substitute.For<IVectorStore>();
        vectorStore
            .SearchAsync(Arg.Any<float[]>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>
            {
                new("chunk-1", "EPF contribution relief is up to RM4,000 for mandatory contributions.",
                    0.92f,
                    new Dictionary<string, string>
                    {
                        ["source_file"] = "reliefs-overview-ya2024-ya2025.md",
                        ["authority"] = "Primary"
                    })
            });

        var embeddingService = new StubEmbeddingService();
        var llmService = new StubLlmService();
        var logger = Substitute.For<ILogger<RagEngine>>();

        var engine = new RagEngine(vectorStore, embeddingService, llmService, logger);

        var result = await engine.AskAsync(new ChatRequest("What is the EPF relief limit?", Language: "EN"));

        Assert.NotNull(result);
        Assert.NotEmpty(result.Answer);
        Assert.NotEmpty(result.Citations);
        Assert.Contains(result.Citations, c => c.SourceFile.Contains("reliefs"));
        Assert.NotEmpty(result.Disclaimer);
    }

    // 14. Full RAG pipeline: tax rate computation question
    [Fact]
    public async Task FullRag_TaxRateComputation()
    {
        var vectorStore = Substitute.For<IVectorStore>();
        vectorStore
            .SearchAsync(Arg.Any<float[]>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>
            {
                new("chunk-rate", "Progressive tax rates: 0% on first RM5,000, 1% on next RM15,000.",
                    0.90f,
                    new Dictionary<string, string>
                    {
                        ["source_file"] = "resident-tax-rates.md",
                        ["authority"] = "Primary"
                    })
            });

        var embeddingService = new StubEmbeddingService();
        var llmService = new StubLlmService();
        var logger = Substitute.For<ILogger<RagEngine>>();

        var engine = new RagEngine(vectorStore, embeddingService, llmService, logger);

        var result = await engine.AskAsync(new ChatRequest("What is the tax rate for income of RM50,000?", Language: "EN"));

        Assert.NotNull(result);
        Assert.Equal("high", result.Confidence);
        Assert.NotEmpty(result.Disclaimer);
    }

    // 15. BM query returns with BM disclaimer
    [Fact]
    public async Task FullRag_BilingualBM_Query()
    {
        var vectorStore = Substitute.For<IVectorStore>();
        vectorStore
            .SearchAsync(Arg.Any<float[]>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>()); // Empty results

        var embeddingService = new StubEmbeddingService();
        var llmService = new StubLlmService();
        var logger = Substitute.For<ILogger<RagEngine>>();

        var engine = new RagEngine(vectorStore, embeddingService, llmService, logger);

        var result = await engine.AskAsync(new ChatRequest("Apakah pelepasan cukai?", Language: "BM"));

        Assert.NotNull(result);
        Assert.Contains("Penafian", result.Disclaimer);
        Assert.Equal("low", result.Confidence); // No chunks found
    }

    // 16. POST /api/chat/ask with valid JWT returns 200
    [Fact]
    public async Task ChatEndpoint_Returns200_WithAuth()
    {
        await RegisterAndAuthenticateAsync("chat-200@example.com");

        var response = await _client.PostAsJsonAsync("/api/chat/ask",
            new ChatRequest("What is the EPF relief limit?"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var chatResponse = JsonSerializer.Deserialize<ChatResponse>(content, JsonOptions);

        Assert.NotNull(chatResponse);
        Assert.NotEmpty(chatResponse.Answer);
        Assert.NotEmpty(chatResponse.Disclaimer);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 17. POST /api/chat/ask without JWT returns 401
    [Fact]
    public async Task ChatEndpoint_Returns401_WithoutAuth()
    {
        // Ensure no auth header
        _client.DefaultRequestHeaders.Authorization = null;

        var response = await _client.PostAsJsonAsync("/api/chat/ask",
            new ChatRequest("What is the EPF relief limit?"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // 18. Multi-domain ambiguous query searches across multiple collections
    [Fact]
    public async Task MultiDomain_AmbiguousQuery()
    {
        var vectorStore = Substitute.For<IVectorStore>();

        // Return different results for different collections
        vectorStore
            .SearchAsync(Arg.Any<float[]>(), "cukai-personal-tax", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>
            {
                new("pt-chunk", "Personal tax info.", 0.80f,
                    new Dictionary<string, string> { ["source_file"] = "personal-tax.md", ["authority"] = "Primary" })
            });

        vectorStore
            .SearchAsync(Arg.Any<float[]>(), "cukai-business-tax", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>
            {
                new("bt-chunk", "Business tax info.", 0.75f,
                    new Dictionary<string, string> { ["source_file"] = "business-tax.md", ["authority"] = "Primary" })
            });

        vectorStore
            .SearchAsync(Arg.Any<float[]>(), "cukai-e-invoicing", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<VectorSearchResult>
            {
                new("ei-chunk", "E-invoicing info.", 0.70f,
                    new Dictionary<string, string> { ["source_file"] = "e-invoicing.md", ["authority"] = "Primary" })
            });

        var embeddingService = new StubEmbeddingService();
        var llmService = new StubLlmService();
        var logger = Substitute.For<ILogger<RagEngine>>();

        var engine = new RagEngine(vectorStore, embeddingService, llmService, logger);

        // "tax in Malaysia" is ambiguous — should search all collections
        var result = await engine.AskAsync(new ChatRequest("tax in Malaysia", Language: "EN"));

        Assert.NotNull(result);
        Assert.NotEmpty(result.Answer);

        // Verify that all 3 collections were searched
        await vectorStore.Received(1).SearchAsync(
            Arg.Any<float[]>(), "cukai-personal-tax", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>());
        await vectorStore.Received(1).SearchAsync(
            Arg.Any<float[]>(), "cukai-business-tax", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>());
        await vectorStore.Received(1).SearchAsync(
            Arg.Any<float[]>(), "cukai-e-invoicing", Arg.Any<int>(), Arg.Any<Dictionary<string, string>?>(), Arg.Any<CancellationToken>());
    }
}
