using System.Threading.RateLimiting;
using ElectronicStore.Api.Responses;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Api.Security;

/// <summary>Per-IP limits for endpoints worth abusing: guessing passwords, flooding mailboxes, running up model bills.</summary>
public static class RateLimitPolicies
{
    public const string Auth = "auth";
    public const string PasswordReset = "password-reset";
    public const string Chatbot = "chatbot";

    public static IServiceCollection AddRateLimitPolicies(this IServiceCollection services)
    {
        services.AddOptions<RateLimitSettings>()
            .BindConfiguration(RateLimitSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = WriteProblemAsync;

            options.AddPolicy(Auth, http => PerClient(http, s => s.AuthPerMinute, TimeSpan.FromMinutes(1)));
            options.AddPolicy(PasswordReset, http => PerClient(http, s => s.PasswordResetPer15Minutes, TimeSpan.FromMinutes(15)));
            options.AddPolicy(Chatbot, http => PerClient(http, s => s.ChatbotPerMinute, TimeSpan.FromMinutes(1)));
        });
    }

    /// <summary>One window per client IP; the IP is the real one once forwarded headers are applied.</summary>
    private static RateLimitPartition<string> PerClient(
        HttpContext http, Func<RateLimitSettings, int> permits, TimeSpan window)
    {
        var settings = http.RequestServices.GetRequiredService<IOptions<RateLimitSettings>>().Value;
        var client = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(client, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits(settings),
            Window = window,
            QueueLimit = 0
        });
    }

    private static async ValueTask WriteProblemAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var http = context.HttpContext;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        await http.RequestServices.GetRequiredService<IProblemDetailsService>().WriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails =
            {
                Status = StatusCodes.Status429TooManyRequests,
                Title = "Too many requests",
                Detail = "Too many requests, please try again later.",
                Extensions = { ["code"] = ApiErrorCodes.RateLimitExceeded }
            }
        });
    }
}
