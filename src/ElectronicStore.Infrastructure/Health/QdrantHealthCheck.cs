using Microsoft.Extensions.Diagnostics.HealthChecks;
using Qdrant.Client;

namespace ElectronicStore.Infrastructure.Health;

/// <summary>Whether the chatbot's knowledge base can be reached.</summary>
internal sealed class QdrantHealthCheck(QdrantClient client) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await client.HealthAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, "Qdrant cannot be reached.", exception);
        }
    }
}
