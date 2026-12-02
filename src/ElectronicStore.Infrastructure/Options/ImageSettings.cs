using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

/// <summary>Folders under wwwroot where uploaded images are stored.</summary>
public sealed class ImageSettings
{
    public const string SectionName = "ImageSettings";

    [Required]
    public string CategoryPath { get; init; } = string.Empty;

    [Required]
    public string BrandPath { get; init; } = string.Empty;

    [Required]
    public string ProductPath { get; init; } = string.Empty;

    [Required]
    public string BannerPath { get; init; } = string.Empty;

    [Required]
    public string AccountPath { get; init; } = string.Empty;
}
