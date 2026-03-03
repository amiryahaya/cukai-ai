using CukaiAI.SharedKernel.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MsHealthStatus = Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus;

namespace CukaiAI.Infrastructure.Services;

public class AppHealthCheckService : IHealthCheckService
{
    private readonly HealthCheckService _healthCheckService;
    private readonly string _version;

    public AppHealthCheckService(HealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
        _version = typeof(AppHealthCheckService).Assembly.GetName().Version?.ToString() ?? "1.0.0";
    }

    public async Task<SharedKernel.Interfaces.HealthStatus> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        var report = await _healthCheckService.CheckHealthAsync(cancellationToken);

        var dependencies = report.Entries.ToDictionary(
            entry => entry.Key,
            entry => new DependencyHealth(
                Status: entry.Value.Status.ToString(),
                Message: entry.Value.Status != MsHealthStatus.Healthy
                    ? entry.Value.Description ?? entry.Value.Exception?.Message
                    : null));

        var overallStatus = report.Status == MsHealthStatus.Healthy
            ? "Healthy"
            : "Unhealthy";

        return new SharedKernel.Interfaces.HealthStatus(overallStatus, _version, dependencies);
    }
}
