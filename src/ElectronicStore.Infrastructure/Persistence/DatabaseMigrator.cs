using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Infrastructure.Persistence;

public static class DatabaseMigrator
{
    /// <summary>
    /// The schema that existed before migrations were introduced. Databases restored from an
    /// old backup already have it, so it is recorded as applied instead of being run.
    /// </summary>
    private const string BaselineMigration = "20261202100011_InitialCreate";

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DatabaseMigrator));

        if (await IsLegacyDatabaseAsync(db))
        {
            logger.LogWarning("Database has tables but no migration history; marking {Migration} as applied", BaselineMigration);
            var history = db.GetService<IHistoryRepository>();
            await db.Database.ExecuteSqlRawAsync(history.GetCreateScript());
            await db.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow(BaselineMigration, ProductInfo.GetVersion())));
        }

        await db.Database.MigrateAsync();
    }

    private static async Task<bool> IsLegacyDatabaseAsync(AppDbContext db)
    {
        if (!await db.Database.CanConnectAsync() || await db.GetService<IHistoryRepository>().ExistsAsync())
            return false;

        var accountsTables = await db.Database
            .SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.tables WHERE name = 'Accounts'")
            .SingleAsync();
        return accountsTables > 0;
    }
}
