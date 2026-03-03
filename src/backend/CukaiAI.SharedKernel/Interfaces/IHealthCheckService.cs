namespace CukaiAI.SharedKernel.Interfaces;

public record HealthStatus(
    string Status,
    string Version,
    Dictionary<string, DependencyHealth> Dependencies);

public record DependencyHealth(string Status, string? Message = null);

public interface IHealthCheckService
{
    Task<HealthStatus> CheckHealthAsync(CancellationToken cancellationToken = default);
}
