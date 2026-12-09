using ElectronicStore.Application.Abstractions.Maintenance;
using ElectronicStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Maintenance;

/// <summary>
/// Asks SQL Server itself to write the backup, so the API needs no access to Docker or to the server's disk.
/// Each backup gets its own time-stamped file, so it never overwrites the file a restore reads.
/// </summary>
internal sealed class SqlServerDatabaseBackup(AppDbContext db, IOptions<BackupSettings> options, TimeProvider clock)
    : IDatabaseBackup
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    public async Task<string> BackupAsync(CancellationToken cancellationToken)
    {
        var database = db.Database.GetDbConnection().Database;
        var fileName = $"{database}-{clock.GetUtcNow():yyyyMMdd-HHmmss}.bak";
        var path = $"{options.Value.Directory.TrimEnd('/')}/{fileName}";

        db.Database.SetCommandTimeout(Timeout);
        // BACKUP takes no parameters for its names; both come from configuration, not from the caller.
        await db.Database.ExecuteSqlRawAsync(
            $"BACKUP DATABASE [{database.Replace("]", "]]")}] TO DISK = N'{path.Replace("'", "''")}' WITH INIT, CHECKSUM",
            cancellationToken);

        return fileName;
    }
}
