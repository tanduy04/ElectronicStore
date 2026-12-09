using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Maintenance;
using ElectronicStore.Application.Abstractions.Payments;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Infrastructure.Authentication;
using ElectronicStore.Infrastructure.Caching;
using ElectronicStore.Infrastructure.Chat;
using ElectronicStore.Infrastructure.Email;
using ElectronicStore.Infrastructure.Health;
using ElectronicStore.Infrastructure.Maintenance;
using ElectronicStore.Infrastructure.Options;
using ElectronicStore.Infrastructure.Outbox;
using ElectronicStore.Infrastructure.Payments;
using ElectronicStore.Infrastructure.Persistence.Interceptors;
using ElectronicStore.Infrastructure.Persistence;
using ElectronicStore.Infrastructure.Storage;
using ElectronicStore.Infrastructure.Time;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using StackExchange.Redis;

namespace ElectronicStore.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "ElectronicStoreConnection";
    public const string RedisConnectionStringName = "Redis";
    private const string RedisInstanceName = "electronicstore:";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddSettings()
            .AddPersistence(configuration)
            .AddChatbot()
            .AddOutbox()
            .AddMaintenance()
            .AddCaching(configuration)
            .AddHealth()
            .AddSingleton<IImageStorage, LocalImageStorage>()
            .AddSingleton<IPasswordHasher, BCryptPasswordHasher>()
            .AddSingleton<ITokenProvider, JwtTokenProvider>()
            .AddSingleton<IEmailService, SmtpEmailService>()
            .AddSingleton<IPaymentGateway, VnPayGateway>()
            .AddScoped<IDatabaseBackup, SqlServerDatabaseBackup>()
            .AddSingleton<TimeProvider>(provider => new StoreTimeProvider(
                TimeZoneInfo.FindSystemTimeZoneById(provider.GetRequiredService<IOptions<AppSettings>>().Value.TimeZone)));

        return services;
    }

    /// <summary>
    /// Memory of each instance, plus Redis when <c>ConnectionStrings:Redis</c> is set. Without Redis the app runs
    /// the same, each instance just keeps its own cache. Redis only degrades the app when it is down.
    /// </summary>
    private static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redis = configuration.GetConnectionString(RedisConnectionStringName);
        if (!string.IsNullOrWhiteSpace(redis))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = ConfigurationOptions.Parse(redis);
                // Start even when Redis is down and reconnect in the background; meanwhile fail at once
                // instead of queueing, so a request never waits on Redis.
                options.ConfigurationOptions.AbortOnConnectFail = false;
                options.ConfigurationOptions.BacklogPolicy = BacklogPolicy.FailFast;
                options.InstanceName = RedisInstanceName;
            });
            services.AddHealthChecks().AddCheck<RedisHealthCheck>(
                "redis", HealthStatus.Degraded, [HealthTags.Ready], TimeSpan.FromSeconds(5));
        }

        services.AddHybridCache().AddSerializerFactory<CacheSerializerFactory>();
        services.AddSingleton<ICacheService, HybridCacheService>();

        return services;
    }

    /// <summary>
    /// The database is required; Qdrant only degrades the app, because everything but the chatbot works without it.
    /// </summary>
    private static IServiceCollection AddHealth(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("database", tags: [HealthTags.Ready])
            .AddCheck<QdrantHealthCheck>("qdrant", HealthStatus.Degraded, [HealthTags.Ready], TimeSpan.FromSeconds(5));

        return services;
    }

    /// <summary>Domain events are saved with the change and handled in the background.</summary>
    private static IServiceCollection AddOutbox(this IServiceCollection services)
    {
        services.AddSingleton<OutboxProcessor>();
        services.AddHostedService<OutboxBackgroundService>();

        return services;
    }

    /// <summary>Clears out data that is only kept for a while.</summary>
    private static IServiceCollection AddMaintenance(this IServiceCollection services)
    {
        services.AddSingleton<MaintenanceJob>();
        services.AddHostedService<MaintenanceBackgroundService>();

        return services;
    }

    /// <summary>Gemini answers and embeds; Qdrant stores the knowledge base.</summary>
    private static IServiceCollection AddChatbot(this IServiceCollection services)
    {
        services.AddHttpClient<GeminiClient>((provider, client) =>
        {
            client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<GeminiSettings>>().Value.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddTransient<IChatModel>(provider => provider.GetRequiredService<GeminiClient>());
        services.AddTransient<ITextEmbedder>(provider => provider.GetRequiredService<GeminiClient>());

        services.AddSingleton(provider =>
        {
            var qdrant = provider.GetRequiredService<IOptions<QdrantSettings>>().Value;
            return new QdrantClient(qdrant.Host, qdrant.Port);
        });
        services.AddScoped<IVectorStore, QdrantVectorStore>();
        services.AddSingleton<IKnowledgeSource, QaFileKnowledgeSource>();

        return services;
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Run in this order: events go to the outbox, soft deletes become updates, then get stamped, then get logged.
        services.AddScoped<ISaveChangesInterceptor, OutboxInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, SoftDeleteInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, AuditLogInterceptor>();

        services.AddDbContext<AppDbContext>((provider, options) => options
            .UseSqlServer(configuration.GetConnectionString(ConnectionStringName))
            .AddInterceptors(provider.GetServices<ISaveChangesInterceptor>())
            // Order and import history keeps pointing at products and suppliers deleted later on purpose.
            .ConfigureWarnings(warnings => warnings.Ignore(
                CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        return services;
    }

    /// <summary>Binds every settings section and fails at startup when one is missing or invalid.</summary>
    private static IServiceCollection AddSettings(this IServiceCollection services) => services
        .AddValidatedOptions<AppSettings>(AppSettings.SectionName)
        .AddValidatedOptions<JwtSettings>(JwtSettings.SectionName)
        .AddValidatedOptions<EmailSettings>(EmailSettings.SectionName)
        .AddValidatedOptions<VnPaySettings>(VnPaySettings.SectionName)
        .AddValidatedOptions<GeminiSettings>(GeminiSettings.SectionName)
        .AddValidatedOptions<QdrantSettings>(QdrantSettings.SectionName)
        .AddValidatedOptions<OutboxSettings>(OutboxSettings.SectionName)
        .AddValidatedOptions<BackupSettings>(BackupSettings.SectionName)
        .AddValidatedOptions<CacheSettings>(CacheSettings.SectionName)
        .AddValidatedOptions<MaintenanceSettings>(MaintenanceSettings.SectionName)
        .AddValidatedOptions<ImageSettings>(ImageSettings.SectionName);

    private static IServiceCollection AddValidatedOptions<TOptions>(this IServiceCollection services, string sectionName)
        where TOptions : class
    {
        services.AddOptions<TOptions>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
