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

public class AuthIntegrationTests : IAsyncLifetime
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

    private async Task<AuthResponse> RegisterUserAsync(string email = "test@example.com")
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(email, "Password123!", "Test User", "EN"));
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<AuthResponse>(content, JsonOptions)!;

        // Give PDPA consent (required by ConsentCheckMiddleware)
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        await _client.PostAsJsonAsync("/api/consent",
            new { DataCollectionConsent = true, DataProcessingConsent = true, DataStorageConsent = true });
        _client.DefaultRequestHeaders.Authorization = null;

        return auth;
    }

    // 11. Register creates user in DB
    [Fact]
    public async Task Register_CreatesUser_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("register-test@example.com", "Password123!", "Test User", "EN"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<AuthResponse>(content, JsonOptions);

        Assert.NotNull(auth);
        Assert.NotEmpty(auth.AccessToken);
        Assert.NotEmpty(auth.RefreshToken);
        Assert.Equal("register-test@example.com", auth.User.Email);
        Assert.Equal("Test User", auth.User.FullName);
        Assert.Equal("EN", auth.User.Language);
    }

    // 12. Login returns JWT
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwt()
    {
        await RegisterUserAsync("login-test@example.com");

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("login-test@example.com", "Password123!"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<AuthResponse>(content, JsonOptions);

        Assert.NotNull(auth);
        Assert.NotEmpty(auth.AccessToken);
        Assert.Equal("login-test@example.com", auth.User.Email);
    }

    // 13. Login rejects invalid password
    [Fact]
    public async Task Login_WithInvalidPassword_Returns401()
    {
        await RegisterUserAsync("invalid-pwd@example.com");

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("invalid-pwd@example.com", "WrongPassword!"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // 14. Protected endpoint returns 401 without token
    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // 15. Protected endpoint returns 200 with valid token
    [Fact]
    public async Task ProtectedEndpoint_WithToken_Returns200()
    {
        var auth = await RegisterUserAsync("protected-test@example.com");

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var response = await _client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<UserDto>(content, JsonOptions);

        Assert.NotNull(user);
        Assert.Equal("protected-test@example.com", user.Email);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 16. Language update persists
    [Fact]
    public async Task LanguageUpdate_PersistsToDb()
    {
        var auth = await RegisterUserAsync("lang-test@example.com");

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var updateResponse = await _client.PutAsJsonAsync("/api/users/language",
            new UpdateLanguageRequest("BM"));

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        // Verify the language persisted
        var getResponse = await _client.GetAsync("/api/users/me");
        var content = await getResponse.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<UserDto>(content, JsonOptions);

        Assert.NotNull(user);
        Assert.Equal("BM", user.Language);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    // 17. EF Core migration applies successfully (DB is created in InitializeAsync)
    [Fact]
    public async Task EfCore_DatabaseCreated_Successfully()
    {
        using var scope = _app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CukaiAI.Infrastructure.Data.CukaiDbContext>();

        var canConnect = await db.Database.CanConnectAsync();
        Assert.True(canConnect);
    }
}
