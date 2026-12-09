using MediatR;

namespace ElectronicStore.Application.Features.Backups.Commands.BackupDatabase;

/// <summary>Backs the database up now; returns the backup file's name.</summary>
public sealed record BackupDatabaseCommand : IRequest<string>;
