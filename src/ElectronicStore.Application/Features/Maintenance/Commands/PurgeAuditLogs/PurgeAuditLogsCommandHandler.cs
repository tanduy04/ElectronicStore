using ElectronicStore.Application.Abstractions.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Maintenance.Commands.PurgeAuditLogs;

internal sealed class PurgeAuditLogsCommandHandler(IAppDbContext db) : IRequestHandler<PurgeAuditLogsCommand, int>
{
    public Task<int> Handle(PurgeAuditLogsCommand request, CancellationToken cancellationToken) =>
        db.AuditLogs.Where(log => log.TimestampUtc < request.BeforeUtc).ExecuteDeleteAsync(cancellationToken);
}
