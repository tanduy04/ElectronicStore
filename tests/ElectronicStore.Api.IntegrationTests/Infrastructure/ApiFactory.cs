using ElectronicStore.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Respawn;
using Testcontainers.MsSql;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Hosts the real API against a throwaway SQL Server container.
/// One instance is shared by every test in <see cref="ApiCollection"/>.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string JwtSecret = "integration-tests-secret-key-0123456789";
    public const string VnPayHashSecret = "INTEGRATIONTESTSHASHSECRET000000";
    public const string VnPayTmnCode = "TESTTMN1";

    private readonly MsSqlContainer _sql = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    private Respawner _respawner = null!;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();

        ConnectionString = new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            InitialCatalog = "ElectronicStoreTests"
        }.ConnectionString;

        await WithDbAsync(async db =>
        {
            await db.Database.EnsureCreatedAsync();
            db.Roles.AddRange(
                new Role { RoleName = Roles.Admin },
                new Role { RoleName = Roles.Employee },
                new Role { RoleName = Roles.Customer });
            await db.SaveChangesAsync();
        });

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = ["Roles"],
            WithReseed = true
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
        Emails.Clear();
    }

    public async Task WithDbAsync(Func<ElectronicStoreContext, Task> action)
    {
        using var scope = Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<ElectronicStoreContext>());
    }

    public async Task<T> WithDbAsync<T>(Func<ElectronicStoreContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<ElectronicStoreContext>());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:ElectronicStoreConnection", ConnectionString);
        builder.UseSetting("JwtSettings:SecretKey", JwtSecret);
        builder.UseSetting("Gemini:ApiKey", "test-gemini-key");
        builder.UseSetting("VNPay:TmnCode", VnPayTmnCode);
        builder.UseSetting("VNPay:HashSecret", VnPayHashSecret);
        builder.UseSetting("AppSettings:BaseUrl", "http://test/");

        // Nothing listens here, so outgoing calls fail fast instead of reaching real services.
        builder.UseSetting("EmailSettings:SmtpServer", "127.0.0.1");
        builder.UseSetting("EmailSettings:Password", "unused");
        builder.UseSetting("Qdrant:Host", "127.0.0.1");
        builder.UseSetting("Qdrant:Port", "1");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<EmailService>();
            services.AddSingleton<FakeEmailService>();
            services.AddSingleton<EmailService>(sp => sp.GetRequiredService<FakeEmailService>());
        });
    }

    public FakeEmailService Emails => Services.GetRequiredService<FakeEmailService>();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _sql.DisposeAsync();
    }
}

[CollectionDefinition(nameof(ApiCollection))]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";
    public const string Customer = "Customer";
}
