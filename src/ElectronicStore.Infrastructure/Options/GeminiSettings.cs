using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class GeminiSettings
{
    public const string SectionName = "Gemini";

    [Required]
    public string ApiKey { get; init; } = string.Empty;

    [Required, Url]
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta/";

    /// <summary>Tried in order until one answers.</summary>
    [Required, MinLength(1)]
    public string[] ChatModels { get; init; } = ["gemini-2.5-flash", "gemini-2.5-flash-lite"];

    [Required]
    public string EmbeddingModel { get; init; } = "gemini-embedding-001";
}
