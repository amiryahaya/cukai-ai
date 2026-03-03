using System.Net;
using System.Text.Json;
using CukaiAI.SharedKernel.Interfaces;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CukaiAI.Tests.Integration;

public class HealthIntegrationTests : IAsyncLifetime
{
    private PostgreSqlContainer _postgres = null!;
    private RedisContainer _redis = null!;
    private DotNet.Testcontainers.Containers.IContainer _qdrant = null!;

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
    }

    public async Task DisposeAsync()
    {
        await Task.WhenAll(
            _postgres.DisposeAsync().AsTask(),
            _redis.DisposeAsync().AsTask(),
            _qdrant.DisposeAsync().AsTask());
    }

    private WebApplicationFactory<Program> CreateApp()
    {
        var qdrantGrpcPort = _qdrant.GetMappedPublicPort(6334);

        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:PostgreSQL", _postgres.GetConnectionString());
                builder.UseSetting("ConnectionStrings:Redis", _redis.GetConnectionString());
                builder.UseSetting("Qdrant:Host", "localhost");
                builder.UseSetting("Qdrant:Port", qdrantGrpcPort.ToString());
            });
    }

    [Fact]
    public async Task Api_StartsSuccessfully_WithAllDependencies()
    {
        await using var app = CreateApp();
        var client = app.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostgreSQL_Connection_Succeeds()
    {
        await using var app = CreateApp();
        var client = app.CreateClient();

        var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Healthy", health.Dependencies["postgresql"].Status);
    }

    [Fact]
    public async Task Redis_Connection_Succeeds()
    {
        await using var app = CreateApp();
        var client = app.CreateClient();

        var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Healthy", health.Dependencies["redis"].Status);
    }

    [Fact]
    public async Task Qdrant_Connection_Succeeds()
    {
        await using var app = CreateApp();
        var client = app.CreateClient();

        var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Healthy", health.Dependencies["qdrant"].Status);
    }
}
