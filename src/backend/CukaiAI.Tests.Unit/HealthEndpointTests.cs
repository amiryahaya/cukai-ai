using System.Net;
using System.Text.Json;
using CukaiAI.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

public class HealthEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [Fact]
    public async Task HealthEndpoint_ReturnsOk_WithVersionInfo()
    {
        var mockService = Substitute.For<IHealthCheckService>();
        mockService.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(new HealthStatus(
                "Healthy",
                "1.0.0",
                new Dictionary<string, DependencyHealth>
                {
                    ["postgresql"] = new("Healthy"),
                    ["redis"] = new("Healthy"),
                    ["qdrant"] = new("Healthy")
                }));

        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(IHealthCheckService));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddSingleton(mockService);
                });
            });

        var client = app.CreateClient();
        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Healthy", health.Status);
        Assert.NotEmpty(health.Version);
    }

    [Fact]
    public async Task HealthEndpoint_ReportsUnhealthy_WhenDbUnavailable()
    {
        var mockService = Substitute.For<IHealthCheckService>();
        mockService.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(new HealthStatus(
                "Unhealthy",
                "1.0.0",
                new Dictionary<string, DependencyHealth>
                {
                    ["postgresql"] = new("Unhealthy", "Connection refused"),
                    ["redis"] = new("Healthy"),
                    ["qdrant"] = new("Healthy")
                }));

        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(IHealthCheckService));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddSingleton(mockService);
                });
            });

        var client = app.CreateClient();
        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Unhealthy", health.Status);
        Assert.Equal("Unhealthy", health.Dependencies["postgresql"].Status);
        Assert.Equal("Connection refused", health.Dependencies["postgresql"].Message);
    }

    [Fact]
    public async Task HealthEndpoint_ReportsUnhealthy_WhenRedisUnavailable()
    {
        var mockService = Substitute.For<IHealthCheckService>();
        mockService.CheckHealthAsync(Arg.Any<CancellationToken>())
            .Returns(new HealthStatus(
                "Unhealthy",
                "1.0.0",
                new Dictionary<string, DependencyHealth>
                {
                    ["postgresql"] = new("Healthy"),
                    ["redis"] = new("Unhealthy", "Connection refused"),
                    ["qdrant"] = new("Healthy")
                }));

        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(IHealthCheckService));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddSingleton(mockService);
                });
            });

        var client = app.CreateClient();
        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var health = JsonSerializer.Deserialize<HealthStatus>(content, JsonOptions);

        Assert.NotNull(health);
        Assert.Equal("Unhealthy", health.Status);
        Assert.Equal("Unhealthy", health.Dependencies["redis"].Status);
    }
}
