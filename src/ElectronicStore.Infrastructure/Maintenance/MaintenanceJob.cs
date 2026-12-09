using ElectronicStore.Application.Features.Maintenance.Commands.PurgeAuditLogs;
using ElectronicStore.Application.Features.Maintenance.Commands.PurgeDeletedImages;
using ElectronicStore.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Maintenance;

/// <summary>Removes data kept only for a while: handled outbox messages, old audit logs and images of long deleted records.</summary>
public sealed class MaintenanceJob(
    IServiceScopeFactory scopes, IOptions<MaintenanceSettings> options, TimeProvider clock, ILogger<MaintenanceJob> logger)
{
    private readonly MaintenanceSettings _settings = options.Value;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        using var scope = scopes.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = clock.GetUtcNow().UtcDateTime;

        var outboxCutoff = now.AddDays(-_settings.ProcessedOutboxRetentionDays);
        var outbox = await db.OutboxMessages
            .Where(m => m.ProcessedOnUtc < outboxCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var auditLogs = await sender.Send(
            new PurgeAuditLogsCommand(now.AddDays(-_settings.AuditLogRetentionDays)), cancellationToken);

        var images = await sender.Send(
            new PurgeDeletedImagesCommand(now.AddDays(-_settings.DeletedImageRetentionDays)), cancellationToken);

        logger.LogInformation(
            "Maintenance removed {OutboxMessages} outbox messages, {AuditLogs} audit logs and {Images} images",
            outbox, auditLogs, images);
    }
}
