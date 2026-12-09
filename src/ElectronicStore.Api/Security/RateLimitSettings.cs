using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Api.Security;

/// <summary>Requests one client IP may make per window, by kind of endpoint.</summary>
public sealed class RateLimitSettings
{
    public const string SectionName = "RateLimiting";

    /// <summary>Login, register and refresh token, per minute.</summary>
    [Range(1, int.MaxValue)]
    public int AuthPerMinute { get; init; } = 10;

    /// <summary>Forgot and reset password, per 15 minutes.</summary>
    [Range(1, int.MaxValue)]
    public int PasswordResetPer15Minutes { get; init; } = 5;

    /// <summary>Chatbot questions, which each cost model calls, per minute.</summary>
    [Range(1, int.MaxValue)]
    public int ChatbotPerMinute { get; init; } = 20;
}
