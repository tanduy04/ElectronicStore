using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Outbox;

/// <summary>Runs <see cref="OutboxProcessor"/> every few seconds while the app is up.</summary>
internal sealed class OutboxBackgroundService(
    OutboxProcessor processor, IOptions<OutboxSettings> options, ILogger<OutboxBackgroundService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        if (!settings.Enabled)
            return;

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.IntervalSeconds));
        do
        {
            try
            {
                // Keep going while full batches come back, so a backlog drains without waiting.
                while (await processor.ProcessAsync(stoppingToken) == settings.BatchSize)
                {
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Processing the outbox failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
