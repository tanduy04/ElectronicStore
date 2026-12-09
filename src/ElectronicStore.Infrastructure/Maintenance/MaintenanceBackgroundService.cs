using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Maintenance;

/// <summary>Runs <see cref="MaintenanceJob"/> at startup and then every <see cref="MaintenanceSettings.IntervalHours"/>.</summary>
internal sealed class MaintenanceBackgroundService(
    MaintenanceJob job, IOptions<MaintenanceSettings> options, ILogger<MaintenanceBackgroundService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        if (!settings.Enabled)
            return;

        using var timer = new PeriodicTimer(TimeSpan.FromHours(settings.IntervalHours));
        do
        {
            try
            {
                await job.RunAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Maintenance failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
