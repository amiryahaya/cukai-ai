using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CukaiAI.Tests.Integration;

/// <summary>
/// Sprint 6: Form Filler Engine integration tests.
/// Tests the full pipeline: upload EA → extract → generate e-BE draft → review.
/// </summary>
public class FormFillerIntegrationTests : IAsyncLifetime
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
            .WithDatabase("cukai_ai_form_test")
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

        // Upgrade to Basic (Free tier has 0 form generations)
        await _client.PostAsJsonAsync("/api/subscription/upgrade",
            new { Tier = "Basic" });

        return auth;
    }

    // Valid JPEG magic bytes for file signature validation
    private static byte[] CreateJpegBytes(int totalSize = 1024)
    {
        var bytes = new byte[totalSize];
        bytes[0] = 0xFF; bytes[1] = 0xD8; bytes[2] = 0xFF;
        return bytes;
    }

    private async Task<DocumentDto> UploadAndExtractAsync(string suffix = "")
    {
        // Upload EA form
        var fileContent = new ByteArrayContent(CreateJpegBytes());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        var formData = new MultipartFormDataContent();
        formData.Add(fileContent, "file", $"test-ea{suffix}.jpg");

        var uploadResponse = await _client.PostAsync("/api/documents/upload?assessmentYear=2024&documentType=EAForm", formData);
        Assert.Equal(HttpStatusCode.Created, uploadResponse.StatusCode);

        var uploadContent = await uploadResponse.Content.ReadAsStringAsync();
        var doc = JsonSerializer.Deserialize<DocumentDto>(uploadContent, JsonOptions)!;

        // Trigger extraction (stub extractor returns GrossSalary=84000, EPF=9240, SOCSO=237.60, PCB=5040)
        var extractResponse = await _client.PostAsync($"/api/documents/{doc.Id}/extract", null);
        Assert.Equal(HttpStatusCode.OK, extractResponse.StatusCode);

        return doc;
    }

    // 22. Generate a complete e-BE draft with computation trail
    [Fact]
    public async Task GenerateDraft_CompleteForm_WithTrail()
    {
        await RegisterAndAuthAsync("form-draft@example.com");

        var doc = await UploadAndExtractAsync();

        // Generate draft
        var request = new GenerateDraftRequest(doc.Id);
        var response = await _client.PostAsJsonAsync("/api/forms/generate-draft", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var draft = JsonSerializer.Deserialize<EBEFormDraft>(content, JsonOptions);

        Assert.NotNull(draft);
        Assert.NotEqual(Guid.Empty, draft.Id);
        Assert.Equal(2024, draft.AssessmentYear);
        Assert.Equal(84_000m, draft.EmploymentIncome);     // From stub EA
        Assert.True(draft.AggregateIncome > 0);
        Assert.True(draft.TotalRelief > 0);
        Assert.True(draft.ChargeableIncome > 0);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 23. Draft includes step-by-step computation trail
    [Fact]
    public async Task GenerateDraft_IncludesComputationTrail()
    {
        await RegisterAndAuthAsync("form-trail@example.com");

        var doc = await UploadAndExtractAsync();

        var request = new GenerateDraftRequest(doc.Id);
        var response = await _client.PostAsJsonAsync("/api/forms/generate-draft", request);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var draft = JsonSerializer.Deserialize<EBEFormDraft>(content, JsonOptions);

        Assert.NotNull(draft);
        Assert.NotNull(draft.ComputationTrail);
        Assert.True(draft.ComputationTrail.Count > 5,
            $"Expected at least 6 computation steps, got {draft.ComputationTrail.Count}");

        // Check that key steps are present
        Assert.Contains(draft.ComputationTrail, s => s.Step.Contains("Employment Income"));
        Assert.Contains(draft.ComputationTrail, s => s.Step.Contains("Chargeable Income"));
        Assert.Contains(draft.ComputationTrail, s => s.Step.Contains("Tax Payable"));

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 24. GET review endpoint returns field-by-field explanations
    [Fact]
    public async Task ReviewEndpoint_ReturnsExplanations()
    {
        await RegisterAndAuthAsync("form-review@example.com");

        var doc = await UploadAndExtractAsync();

        // Generate draft first
        var genRequest = new GenerateDraftRequest(doc.Id);
        var genResponse = await _client.PostAsJsonAsync("/api/forms/generate-draft", genRequest);
        genResponse.EnsureSuccessStatusCode();
        var genContent = await genResponse.Content.ReadAsStringAsync();
        var draft = JsonSerializer.Deserialize<EBEFormDraft>(genContent, JsonOptions)!;

        // Get review
        var reviewResponse = await _client.GetAsync($"/api/forms/{draft.Id}/review?language=EN");
        Assert.Equal(HttpStatusCode.OK, reviewResponse.StatusCode);

        var reviewContent = await reviewResponse.Content.ReadAsStringAsync();
        var review = JsonSerializer.Deserialize<List<FieldExplanation>>(reviewContent, JsonOptions);

        Assert.NotNull(review);
        Assert.True(review.Count >= 10, $"Expected at least 10 explanations, got {review.Count}");

        // Check key fields are explained
        Assert.Contains(review, e => e.FieldName.Contains("Employment Income"));
        Assert.Contains(review, e => e.FieldName.Contains("Individual Relief"));
        Assert.Contains(review, e => e.FieldName.Contains("EPF"));
        Assert.Contains(review, e => e.FieldName.Contains("Disclaimer"));

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 25. Overpaid PCB scenario → negative TaxPayable (refund)
    [Fact]
    public async Task OverpaidPCB_ShowsRefund()
    {
        await RegisterAndAuthAsync("form-refund@example.com");

        var doc = await UploadAndExtractAsync();

        // The stub extractor returns: GrossSalary=84000, EPF=9240, SOCSO=237.60, PCB=5040
        // After reliefs (individual 9000 + EPF capped 7000 + SOCSO capped 237.60 = 16237.60),
        // chargeable income = 84000 - 16237.60 = 67762.40
        // Tax on 67762.40:
        //   0-5000: 0
        //   5001-20000: 150
        //   20001-35000: 450
        //   35001-50000: 900
        //   50001-67762.40: 17762.40 * 11% = 1953.86
        //   Total: 3453.86
        // No rebate (chargeable > 35K)
        // PCB = 5040
        // Tax payable = 3453.86 - 5040 = -1586.14 (refund)

        var request = new GenerateDraftRequest(doc.Id);
        var response = await _client.PostAsJsonAsync("/api/forms/generate-draft", request);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var draft = JsonSerializer.Deserialize<EBEFormDraft>(content, JsonOptions);

        Assert.NotNull(draft);
        // TaxPayable should be negative (refund) because PCB (5040) > actual tax
        Assert.True(draft.TaxPayable < 0,
            $"Expected negative TaxPayable (refund), got {draft.TaxPayable}");

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
