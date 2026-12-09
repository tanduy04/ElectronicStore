using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    /// <summary>HMAC-SHA256 needs at least 256 bits.</summary>
    [Required, MinLength(32)]
    public string SecretKey { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Range(1, 24 * 60)]
    public int AccessTokenExpirationMinutes { get; init; }

    [Range(1, 365)]
    public int RefreshTokenExpirationDays { get; init; }

    /// <summary>How long a password reset link works.</summary>
    [Range(5, 24 * 60)]
    public int PasswordResetTokenMinutes { get; init; } = 30;
}
