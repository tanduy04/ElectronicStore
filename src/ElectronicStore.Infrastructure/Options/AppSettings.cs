using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class AppSettings
{
    public const string SectionName = "AppSettings";

    /// <summary>Public base URL of the API, used to build image links.</summary>
    [Required, Url]
    public string BaseUrl { get; init; } = string.Empty;
}
