using System.Net;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Api.Security;

public static class SecurityExtensions
{
    public const string CorsPolicy = "Frontend";

    /// <summary>Only the configured websites may call the API from a browser, with cookies (the chatbot session).</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services)
    {
        services.AddOptions<CorsSettings>()
            .BindConfiguration(CorsSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddCors();
        services.AddOptions<CorsOptions>()
            .Configure<IOptions<CorsSettings>>((options, settings) => options.AddPolicy(CorsPolicy, policy => policy
                .WithOrigins(settings.Value.AllowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

        return services;
    }

    /// <summary>Takes the client IP and scheme from the headers of trusted reverse proxies only.</summary>
    public static IServiceCollection AddTrustedProxies(this IServiceCollection services)
    {
        services.AddOptions<ProxySettings>()
            .BindConfiguration(ProxySettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ForwardedHeadersOptions>()
            .Configure<IOptions<ProxySettings>>((options, settings) =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

                foreach (var proxy in settings.Value.KnownProxies)
                    options.KnownProxies.Add(IPAddress.Parse(proxy));

                foreach (var network in settings.Value.KnownNetworks)
                    options.KnownNetworks.Add(ProxySettings.TryParseNetwork(network)!);
            });

        return services;
    }
}
