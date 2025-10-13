using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace McpServer.Template.HealthChecks;

/// <summary>
/// Simple health check for MCP server - just verifies the server is running
/// </summary>
public class McpServerHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Simple check - if we can execute this code, the server is running
        var data = new Dictionary<string, object>
        {
            ["timestamp"] = DateTime.UtcNow.ToString("O"),
            ["status"] = "running"
        };

        return Task.FromResult(HealthCheckResult.Healthy(
            "MCP server is running",
            data: data));
    }
}