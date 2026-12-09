using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Infrastructure.Maintenance;
using ElectronicStore.Infrastructure.Outbox;
using ElectronicStore.Infrastructure.Persistence;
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

    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    private Respawner _respawner = null!;

    public string ConnectionString { get; private set; } = string.Empty;

    /// <summary>Uploaded images land here instead of the tracked wwwroot.</summary>
    public string WebRoot { get; } = Directory.CreateTempSubdirectory("electronicstore-tests-").FullName;

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();

        ConnectionString = new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            InitialCatalog = "ElectronicStoreTests"
        }.ConnectionString;

        // Starting the host runs the migrations, which also seed the roles.
        _ = Services;

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = ["Roles", "__EFMigrationsHistory"],
            WithReseed = true
        });
    }

    /// <summary>Gives the next test an empty database, outbox, chatbot and upload folder.</summary>
    public async Task ResetAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
        Emails.Clear();
        ChatModel.Reset();
        await KnowledgeBase.ClearAsync(CancellationToken.None);
        await ClearCacheAsync();

        foreach (var file in Directory.EnumerateFiles(WebRoot))
            File.Delete(file);

        foreach (var directory in Directory.EnumerateDirectories(WebRoot))
            Directory.Delete(directory, recursive: true);
    }

    /// <summary>
    /// Makes the database refuse every insert into <paramref name="table"/> until disposed, to test
    /// failures that get past validation.
    /// </summary>
    public async Task<IAsyncDisposable> RejectInsertsAsync(string table)
    {
        var trigger = $"Reject_{table}";
        await ExecuteSqlAsync($"CREATE TRIGGER [{trigger}] ON [{table}] INSTEAD OF INSERT AS THROW 50000, 'Insert rejected by test.', 1;");
        return new AsyncDisposable(() => ExecuteSqlAsync($"DROP TRIGGER [{trigger}];"));
    }

    private async Task ExecuteSqlAsync(string sql)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private sealed class AsyncDisposable(Func<Task> dispose) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync() => await dispose();
    }

    public async Task WithDbAsync(Func<AppDbContext, Task> action)
    {
        using var scope = Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting(WebHostDefaults.WebRootKey, WebRoot);

        builder.UseSetting("ConnectionStrings:ElectronicStoreConnection", ConnectionString);
        builder.UseSetting("JwtSettings:SecretKey", JwtSecret);
        builder.UseSetting("Gemini:ApiKey", "test-gemini-key");
        builder.UseSetting("VNPay:TmnCode", VnPayTmnCode);
        builder.UseSetting("VNPay:HashSecret", VnPayHashSecret);
        builder.UseSetting("AppSettings:BaseUrl", "http://test/");
        // Tests compare business dates with DateTime.Now, so the store runs in the machine's time zone.
        builder.UseSetting("AppSettings:TimeZone", TimeZoneInfo.Local.Id);

        // Nothing listens here, so outgoing calls fail fast instead of reaching real services.
        builder.UseSetting("EmailSettings:SmtpServer", "127.0.0.1");
        builder.UseSetting("EmailSettings:Password", "unused");
        builder.UseSetting("Qdrant:Host", "127.0.0.1");
        builder.UseSetting("Qdrant:Port", "1");

        // Tests run the outbox and the clean-up themselves, so they know when the side effects happened.
        builder.UseSetting("Outbox:Enabled", "false");
        builder.UseSetting("Maintenance:Enabled", "false");

        // A folder that exists in the SQL Server container.
        builder.UseSetting("Backup:Directory", "/var/opt/mssql/data");

        // Every test logs in from the same address; the limits get their own tests.
        builder.UseSetting("RateLimiting:AuthPerMinute", "100000");
        builder.UseSetting("RateLimiting:PasswordResetPer15Minutes", "100000");
        builder.UseSetting("RateLimiting:ChatbotPerMinute", "100000");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailService>();
            services.AddSingleton<FakeEmailService>();
            services.AddSingleton<IEmailService>(sp => sp.GetRequiredService<FakeEmailService>());

            services.RemoveAll<IChatModel>();
            services.AddSingleton<FakeChatModel>();
            services.AddSingleton<IChatModel>(sp => sp.GetRequiredService<FakeChatModel>());

            services.RemoveAll<IVectorStore>();
            services.AddSingleton<FakeVectorStore>();
            services.AddSingleton<IVectorStore>(sp => sp.GetRequiredService<FakeVectorStore>());
        });
    }

    /// <summary>Forgets every cached read, as needed after data changed behind the API's back.</summary>
    public Task ClearCacheAsync() =>
        Services.GetRequiredService<ICacheService>().RemoveByTagsAsync(CacheTags.All, CancellationToken.None);

    public FakeEmailService Emails => Services.GetRequiredService<FakeEmailService>();

    /// <summary>Handles every waiting outbox message, as the background service would.</summary>
    public async Task ProcessOutboxAsync()
    {
        var processor = Services.GetRequiredService<OutboxProcessor>();
        while (await processor.ProcessAsync(CancellationToken.None) > 0)
        {
        }
    }

    /// <summary>Runs the clean-up once, as the background service would.</summary>
    public Task RunMaintenanceAsync() =>
        Services.GetRequiredService<MaintenanceJob>().RunAsync(CancellationToken.None);

    public FakeChatModel ChatModel => Services.GetRequiredService<FakeChatModel>();

    public FakeVectorStore KnowledgeBase => Services.GetRequiredService<FakeVectorStore>();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _sql.DisposeAsync();
        Directory.Delete(WebRoot, recursive: true);
    }
}

[CollectionDefinition(nameof(ApiCollection))]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>;
