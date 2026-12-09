using Serilog;

namespace ElectronicStore.Api.Observability;

public static class LoggingExtensions
{
    /// <summary>
    /// Structured logs through Serilog, configured from the <c>Serilog</c> section. Every entry carries the
    /// request's TraceId, the same one returned in error responses, so a user's report leads to its logs.
    /// </summary>
    public static WebApplicationBuilder AddStructuredLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, logger) => logger
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        return builder;
    }

    public static WebApplication UseRequestLogging(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        return app;
    }
}
