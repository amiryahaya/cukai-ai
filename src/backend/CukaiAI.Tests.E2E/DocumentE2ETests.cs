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

namespace CukaiAI.Tests.E2E;

public class DocumentE2ETests : IAsyncLifetime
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
            .WithDatabase("cukai_ai_e2e_test")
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

    // 18. Upload_Extract_Retrieve_FullFlow — Register -> upload -> extract -> get extraction
    [Fact]
    public async Task Upload_Extract_Retrieve_FullFlow()
    {
        // Step 1: Register a user
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("e2e-doc@example.com", "Password123!", "E2E Test User", "EN"));
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var registerContent = await registerResponse.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<AuthResponse>(registerContent, JsonOptions)!;

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        // Give PDPA consent (required by ConsentCheckMiddleware)
        await _client.PostAsJsonAsync("/api/consent",
            new { DataCollectionConsent = true, DataProcessingConsent = true, DataStorageConsent = true });

        // Step 2: Upload an EA form document (with valid PDF magic bytes)
        var pdfBytes = new byte[2048];
        pdfBytes[0] = 0x25; pdfBytes[1] = 0x50; pdfBytes[2] = 0x44; pdfBytes[3] = 0x46; // %PDF
        var fileContent = new ByteArrayContent(pdfBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

        var formData = new MultipartFormDataContent();
        formData.Add(fileContent, "file", "ea-form-2024.pdf");

        var uploadResponse = await _client.PostAsync("/api/documents/upload?assessmentYear=2024&documentType=EAForm", formData);
        Assert.Equal(HttpStatusCode.Created, uploadResponse.StatusCode);

        var uploadContent = await uploadResponse.Content.ReadAsStringAsync();
        var uploadedDoc = JsonSerializer.Deserialize<DocumentDto>(uploadContent, JsonOptions)!;

        Assert.NotEqual(Guid.Empty, uploadedDoc.Id);
        Assert.Equal("ea-form-2024.pdf", uploadedDoc.FileName);
        Assert.Equal("Uploaded", uploadedDoc.Status);

        // Step 3: Trigger extraction
        var extractResponse = await _client.PostAsync($"/api/documents/{uploadedDoc.Id}/extract", null);
        Assert.Equal(HttpStatusCode.OK, extractResponse.StatusCode);

        var extractContent = await extractResponse.Content.ReadAsStringAsync();
        var extractionResult = JsonSerializer.Deserialize<ExtractionResultDto>(extractContent, JsonOptions)!;

        Assert.NotNull(extractionResult.Data);
        Assert.Equal(84000.00m, extractionResult.Data.GrossSalary);
        Assert.Equal(9240.00m, extractionResult.Data.EpfEmployee);
        Assert.Equal("Ahmad bin Abdullah", extractionResult.Data.EmployeeName);
        Assert.Equal(2024, extractionResult.Data.AssessmentYear);

        // Step 4: Verify document status is now Extracted
        var getDocResponse = await _client.GetAsync($"/api/documents/{uploadedDoc.Id}");
        Assert.Equal(HttpStatusCode.OK, getDocResponse.StatusCode);

        var getDocContent = await getDocResponse.Content.ReadAsStringAsync();
        var updatedDoc = JsonSerializer.Deserialize<DocumentDto>(getDocContent, JsonOptions)!;
        Assert.Equal("Extracted", updatedDoc.Status);

        // Step 5: Retrieve extraction via GET endpoint
        var getExtractionResponse = await _client.GetAsync($"/api/documents/{uploadedDoc.Id}/extraction");
        Assert.Equal(HttpStatusCode.OK, getExtractionResponse.StatusCode);

        var getExtractionContent = await getExtractionResponse.Content.ReadAsStringAsync();
        var retrievedResult = JsonSerializer.Deserialize<ExtractionResultDto>(getExtractionContent, JsonOptions)!;

        Assert.NotNull(retrievedResult.Data);
        Assert.Equal(extractionResult.Data.GrossSalary, retrievedResult.Data.GrossSalary);
        Assert.Equal(extractionResult.Data.EmployerName, retrievedResult.Data.EmployerName);
        Assert.NotNull(retrievedResult.Data.FieldConfidence);
        Assert.True(retrievedResult.Data.FieldConfidence.Count > 0);

        // Step 6: Verify the document appears in the list
        var listResponse = await _client.GetAsync("/api/documents");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var listContent = await listResponse.Content.ReadAsStringAsync();
        var documents = JsonSerializer.Deserialize<List<DocumentDto>>(listContent, JsonOptions)!;
        Assert.Single(documents);
        Assert.Equal(uploadedDoc.Id, documents[0].Id);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
