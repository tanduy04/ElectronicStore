using ElectronicStore.Application.Abstractions.Maintenance;
using MediatR;

namespace ElectronicStore.Application.Features.Backups.Commands.BackupDatabase;

internal sealed class BackupDatabaseCommandHandler(IDatabaseBackup backup) : IRequestHandler<BackupDatabaseCommand, string>
{
    public Task<string> Handle(BackupDatabaseCommand request, CancellationToken cancellationToken) =>
        backup.BackupAsync(cancellationToken);
}
