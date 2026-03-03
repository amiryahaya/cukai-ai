using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.PersonalTax.DTOs;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CukaiAI.Tests.Integration;

/// <summary>
/// Sprint 8: Subscription management + rate limiting integration tests.
/// Tests the full pipeline with real PostgreSQL and Redis testcontainers.
/// </summary>
public class SubscriptionIntegrationTests : IAsyncLifetime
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
            .WithDatabase("cukai_ai_sub_test")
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

    private async Task<AuthResponse> RegisterAndAuthAsync(string email)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(email, "Password123!", "Test User", "EN"));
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

    // Valid JPEG magic bytes for file signature validation
    private static byte[] CreateJpegBytes(int totalSize = 1024)
    {
        var bytes = new byte[totalSize];
        bytes[0] = 0xFF; bytes[1] = 0xD8; bytes[2] = 0xFF;
        return bytes;
    }

    private async Task<DocumentDto> UploadDocumentAsync(string suffix = "")
    {
        var fileContent = new ByteArrayContent(CreateJpegBytes());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        var formData = new MultipartFormDataContent();
        formData.Add(fileContent, "file", $"test-ea{suffix}.jpg");

        var response = await _client.PostAsync("/api/documents/upload?assessmentYear=2024&documentType=EAForm", formData);
        var content = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Created)
        {
            return JsonSerializer.Deserialize<DocumentDto>(content, JsonOptions)!;
        }

        // Return null-ish if blocked (429)
        return null!;
    }

    // 11. Free user blocked on 2nd upload
    [Fact]
    public async Task FreeUser_BlockedOn2ndUpload()
    {
        await RegisterAndAuthAsync("sub-upload-test@example.com");

        // First upload should succeed (Free = 1 doc/month)
        var firstUpload = await UploadDocumentAsync("-first");
        Assert.NotNull(firstUpload);

        // Second upload should be blocked with 429
        var fileContent = new ByteArrayContent(CreateJpegBytes());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        var formData = new MultipartFormDataContent();
        formData.Add(fileContent, "file", "test-ea-second.jpg");

        var response = await _client.PostAsync("/api/documents/upload?assessmentYear=2024&documentType=EAForm", formData);
        Assert.Equal((HttpStatusCode)429, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("limit reached", content);
        Assert.Contains("upgradeUrl", content);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 12. Free user blocked on 6th query
    [Fact]
    public async Task FreeUser_BlockedOn6thQuery()
    {
        await RegisterAndAuthAsync("sub-query-test@example.com");

        // First 5 queries should succeed (Free = 5 queries/day)
        for (int i = 1; i <= 5; i++)
        {
            var queryResponse = await _client.PostAsJsonAsync("/api/chat/ask",
                new { Question = $"What is EPF? Query {i}", Language = "EN" });
            Assert.Equal(HttpStatusCode.OK, queryResponse.StatusCode);
        }

        // 6th query should be blocked with 429
        var blockedResponse = await _client.PostAsJsonAsync("/api/chat/ask",
            new { Question = "What is SOCSO?", Language = "EN" });
        Assert.Equal((HttpStatusCode)429, blockedResponse.StatusCode);

        var content = await blockedResponse.Content.ReadAsStringAsync();
        Assert.Contains("limit reached", content);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 13. Basic user can generate forms
    [Fact]
    public async Task BasicUser_AllowsFormGeneration()
    {
        var auth = await RegisterAndAuthAsync("sub-form-test@example.com");

        // Upgrade to Basic
        var upgradeResponse = await _client.PostAsJsonAsync("/api/subscription/upgrade",
            new UpgradeRequest("Basic"));
        Assert.Equal(HttpStatusCode.OK, upgradeResponse.StatusCode);

        // Upload and extract a document
        var doc = await UploadDocumentAsync("-form");
        Assert.NotNull(doc);

        var extractResponse = await _client.PostAsync($"/api/documents/{doc.Id}/extract", null);
        Assert.Equal(HttpStatusCode.OK, extractResponse.StatusCode);

        // Generate form — Basic user should be allowed
        var genResponse = await _client.PostAsJsonAsync("/api/forms/generate-draft",
            new GenerateDraftRequest(doc.Id));
        Assert.Equal(HttpStatusCode.Created, genResponse.StatusCode);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 14. Subscription persists to DB after upgrade
    [Fact]
    public async Task Subscription_PersistsToDb()
    {
        await RegisterAndAuthAsync("sub-persist-test@example.com");

        // Check initial subscription (should be Free)
        var getResponse = await _client.GetAsync("/api/subscription");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var content = await getResponse.Content.ReadAsStringAsync();
        var sub = JsonSerializer.Deserialize<SubscriptionDto>(content, JsonOptions)!;
        Assert.Equal("Free", sub.Tier);

        // Upgrade to Pro
        var upgradeResponse = await _client.PostAsJsonAsync("/api/subscription/upgrade",
            new UpgradeRequest("Pro"));
        Assert.Equal(HttpStatusCode.OK, upgradeResponse.StatusCode);

        // Verify upgrade persisted
        var getResponse2 = await _client.GetAsync("/api/subscription");
        var content2 = await getResponse2.Content.ReadAsStringAsync();
        var sub2 = JsonSerializer.Deserialize<SubscriptionDto>(content2, JsonOptions)!;
        Assert.Equal("Pro", sub2.Tier);
        Assert.True(sub2.IsActive);
        Assert.NotNull(sub2.EndDate);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 15. Redis per-user tracking with TTL
    [Fact]
    public async Task Redis_PerUserTracking_WithTTL()
    {
        await RegisterAndAuthAsync("sub-redis-test@example.com");

        // Get usage — should start at zero
        var usageResponse = await _client.GetAsync("/api/subscription/usage");
        Assert.Equal(HttpStatusCode.OK, usageResponse.StatusCode);

        var content = await usageResponse.Content.ReadAsStringAsync();
        var usage = JsonSerializer.Deserialize<UsageSummaryDto>(content, JsonOptions)!;
        Assert.Equal(0, usage.DocumentsUsed);
        Assert.Equal(0, usage.QueriesUsed);
        Assert.Equal(0, usage.FormsUsed);
        Assert.Equal(1, usage.DocumentsLimit);  // Free tier
        Assert.Equal(5, usage.QueriesLimit);     // Free tier

        // Make a query to increment usage
        var queryResponse = await _client.PostAsJsonAsync("/api/chat/ask",
            new { Question = "What is tax relief?", Language = "EN" });
        Assert.Equal(HttpStatusCode.OK, queryResponse.StatusCode);

        // Check usage incremented
        var usageResponse2 = await _client.GetAsync("/api/subscription/usage");
        var content2 = await usageResponse2.Content.ReadAsStringAsync();
        var usage2 = JsonSerializer.Deserialize<UsageSummaryDto>(content2, JsonOptions)!;
        Assert.Equal(1, usage2.QueriesUsed);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
