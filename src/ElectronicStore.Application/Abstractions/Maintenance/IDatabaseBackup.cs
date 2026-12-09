namespace ElectronicStore.Application.Abstractions.Maintenance;

public interface IDatabaseBackup
{
    /// <summary>Writes a full backup of the database and returns the backup file's name.</summary>
    Task<string> BackupAsync(CancellationToken cancellationToken);
}
