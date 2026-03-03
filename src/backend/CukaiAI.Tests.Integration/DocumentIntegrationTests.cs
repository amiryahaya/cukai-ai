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

public class DocumentIntegrationTests : IAsyncLifetime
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
            .WithDatabase("cukai_ai_doc_test")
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

    private async Task UpgradeToProAsync()
    {
        await _client.PostAsJsonAsync("/api/subscription/upgrade",
            new { Tier = "Pro" });
    }

    // Valid JPEG magic bytes for file signature validation
    private static byte[] CreateJpegBytes(int totalSize = 1024)
    {
        var bytes = new byte[totalSize];
        bytes[0] = 0xFF; bytes[1] = 0xD8; bytes[2] = 0xFF; // JPEG SOI marker
        return bytes;
    }

    private async Task<DocumentDto> UploadTestDocumentAsync(string suffix = "")
    {
        var fileContent = new ByteArrayContent(CreateJpegBytes());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

        var formData = new MultipartFormDataContent();
        formData.Add(fileContent, "file", $"test-ea{suffix}.jpg");

        var response = await _client.PostAsync("/api/documents/upload?assessmentYear=2024&documentType=EAForm", formData);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<DocumentDto>(content, JsonOptions)!;
    }

    // 13. Upload_StoresInStorage_ReturnsDocumentId — Upload file, get back ID
    [Fact]
    public async Task Upload_StoresInStorage_ReturnsDocumentId()
    {
        await RegisterAndAuthAsync("doc-upload@example.com");

        var doc = await UploadTestDocumentAsync();

        Assert.NotEqual(Guid.Empty, doc.Id);
        Assert.Equal("test-ea.jpg", doc.FileName);
        Assert.Equal("image/jpeg", doc.ContentType);
        Assert.Equal("EAForm", doc.DocumentType);
        Assert.Equal("Uploaded", doc.Status);
        Assert.Equal(2024, doc.AssessmentYear);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 14. Extract_EAForm_FromSampleImage — Extract returns data (using stub)
    [Fact]
    public async Task Extract_EAForm_FromSampleImage()
    {
        await RegisterAndAuthAsync("doc-extract@example.com");

        var doc = await UploadTestDocumentAsync();

        // Trigger extraction
        var extractResponse = await _client.PostAsync($"/api/documents/{doc.Id}/extract", null);
        Assert.Equal(HttpStatusCode.OK, extractResponse.StatusCode);

        var content = await extractResponse.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ExtractionResultDto>(content, JsonOptions);

        Assert.NotNull(result);
        Assert.NotNull(result.Data);
        Assert.Equal(84000.00m, result.Data.GrossSalary);
        Assert.Equal("Syarikat Contoh Sdn Bhd", result.Data.EmployerName);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 15. Extraction_PersistsToDb — Extraction result stored in DB
    [Fact]
    public async Task Extraction_PersistsToDb()
    {
        await RegisterAndAuthAsync("doc-persist@example.com");

        var doc = await UploadTestDocumentAsync();

        // Trigger extraction
        await _client.PostAsync($"/api/documents/{doc.Id}/extract", null);

        // Verify document status changed
        var getResponse = await _client.GetAsync($"/api/documents/{doc.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var content = await getResponse.Content.ReadAsStringAsync();
        var updatedDoc = JsonSerializer.Deserialize<DocumentDto>(content, JsonOptions);

        Assert.NotNull(updatedDoc);
        Assert.Equal("Extracted", updatedDoc.Status);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 16. GetExtraction_ReturnsFieldsWithConfidence — GET endpoint returns extraction
    [Fact]
    public async Task GetExtraction_ReturnsFieldsWithConfidence()
    {
        await RegisterAndAuthAsync("doc-confidence@example.com");

        var doc = await UploadTestDocumentAsync();

        // Trigger extraction
        await _client.PostAsync($"/api/documents/{doc.Id}/extract", null);

        // Get extraction via GET endpoint
        var getResponse = await _client.GetAsync($"/api/documents/{doc.Id}/extraction");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var content = await getResponse.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ExtractionResultDto>(content, JsonOptions);

        Assert.NotNull(result);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.FieldConfidence);
        Assert.True(result.Data.FieldConfidence.Count > 0);
        Assert.True(result.Data.FieldConfidence.ContainsKey("grossSalary"));

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 17. MultipleDocuments_PerUser_Accessible — Multiple uploads, list returns all
    [Fact]
    public async Task MultipleDocuments_PerUser_Accessible()
    {
        await RegisterAndAuthAsync("doc-multi@example.com");
        await UpgradeToProAsync(); // Free tier only allows 1 doc/month

        // Upload 3 documents
        await UploadTestDocumentAsync("-1");
        await UploadTestDocumentAsync("-2");
        await UploadTestDocumentAsync("-3");

        // List all documents
        var listResponse = await _client.GetAsync("/api/documents");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var content = await listResponse.Content.ReadAsStringAsync();
        var documents = JsonSerializer.Deserialize<List<DocumentDto>>(content, JsonOptions);

        Assert.NotNull(documents);
        Assert.Equal(3, documents.Count);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
