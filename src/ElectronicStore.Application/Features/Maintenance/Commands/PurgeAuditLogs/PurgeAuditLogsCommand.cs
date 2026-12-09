using MediatR;

namespace ElectronicStore.Application.Features.Maintenance.Commands.PurgeAuditLogs;

/// <summary>Deletes audit log entries older than <paramref name="BeforeUtc"/> and returns how many.</summary>
public sealed record PurgeAuditLogsCommand(DateTime BeforeUtc) : IRequest<int>;
