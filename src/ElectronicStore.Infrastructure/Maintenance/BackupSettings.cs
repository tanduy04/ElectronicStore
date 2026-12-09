using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Maintenance;

public sealed class BackupSettings
{
    public const string SectionName = "Backup";

    /// <summary>Folder on the SQL Server machine (not the API's) where backups are written.</summary>
    [Required]
    public string Directory { get; init; } = "/var/opt/mssql/backup";
}
