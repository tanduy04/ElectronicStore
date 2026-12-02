using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class VnPaySettings
{
    public const string SectionName = "VNPay";

    [Required]
    public string TmnCode { get; init; } = string.Empty;

    [Required]
    public string HashSecret { get; init; } = string.Empty;

    [Required, Url]
    public string Url { get; init; } = string.Empty;

    [Required, Url]
    public string ReturnUrl { get; init; } = string.Empty;
}
