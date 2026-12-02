using ElectronicStore.Api.Data;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicStore.Api.IntegrationTests.Persistence;

[Collection(nameof(ApiCollection))]
public class DatabaseMigratorTests(ApiFactory factory)
{
    [Fact]
    public async Task Database_restored_from_an_old_backup_is_baselined_and_keeps_its_data()
    {
        var connectionString = new SqlConnectionStringBuilder(factory.ConnectionString)
        {
            InitialCatalog = "LegacyBaseline"
        }.ConnectionString;
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddDbContext<ElectronicStoreContext>(o => o.UseSqlServer(connectionString))
            .BuildServiceProvider();

        // EnsureCreated builds the same schema as the old backup, without a migration history.
        await WithDbAsync(services, async db =>
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();
            db.Brands.Add(new Brand { BrandName = "Legacy" });
            await db.SaveChangesAsync();
        });

        await services.MigrateDatabaseAsync();

        await WithDbAsync(services, async db =>
        {
            Assert.Contains("20261202100011_InitialCreate", await db.Database.GetAppliedMigrationsAsync());
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal("Legacy", await db.Brands.Select(b => b.BrandName).SingleAsync());
            await db.Database.EnsureDeletedAsync();
        });
    }

    private static async Task WithDbAsync(IServiceProvider services, Func<ElectronicStoreContext, Task> action)
    {
        await using var scope = services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<ElectronicStoreContext>());
    }
}
