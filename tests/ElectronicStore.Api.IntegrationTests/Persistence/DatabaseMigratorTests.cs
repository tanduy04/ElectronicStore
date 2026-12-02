using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicStore.Api.IntegrationTests.Persistence;

[Collection(nameof(ApiCollection))]
public class DatabaseMigratorTests(ApiFactory factory)
{
    [Fact]
    public async Task Database_restored_from_an_old_backup_is_baselined_upgraded_and_keeps_its_data()
    {
        var connectionString = new SqlConnectionStringBuilder(factory.ConnectionString)
        {
            InitialCatalog = "LegacyBaseline"
        }.ConnectionString;
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString))
            .BuildServiceProvider();

        // Same schema as the old backup: the baseline tables, data, and no migration history.
        await WithDbAsync(services, async db =>
        {
            await db.Database.EnsureDeletedAsync();
            await db.GetService<IMigrator>().MigrateAsync(DatabaseMigrator.BaselineMigration);
            await db.Database.ExecuteSqlRawAsync("DROP TABLE [__EFMigrationsHistory]");
            await db.Database.ExecuteSqlRawAsync("INSERT INTO [Brands] ([BrandName], [IsActive]) VALUES (N'Legacy', 1)");
        });

        await services.MigrateDatabaseAsync();

        await WithDbAsync(services, async db =>
        {
            Assert.Contains(DatabaseMigrator.BaselineMigration, await db.Database.GetAppliedMigrationsAsync());
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            var brand = await db.Brands.SingleAsync();
            Assert.Equal("Legacy", brand.BrandName);
            Assert.False(brand.IsDeleted);
            Assert.NotEqual(default, brand.CreatedAt);
            await db.Database.EnsureDeletedAsync();
        });
    }

    private static async Task WithDbAsync(IServiceProvider services, Func<AppDbContext, Task> action)
    {
        await using var scope = services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
