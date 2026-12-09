using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class AppSettings : IValidatableObject
{
    public const string SectionName = "AppSettings";

    /// <summary>Public base URL of the API, used to build image links.</summary>
    [Required, Url]
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>Public URL of the website, used to build links in emails.</summary>
    [Required, Url]
    public string FrontendUrl { get; init; } = string.Empty;

    /// <summary>The store's time zone (IANA id); order dates, sale windows and statistics follow its clock.</summary>
    [Required]
    public string TimeZone { get; init; } = "Asia/Ho_Chi_Minh";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!TimeZoneInfo.TryFindSystemTimeZoneById(TimeZone, out _))
            yield return new ValidationResult($"'{TimeZone}' is not a known time zone.", [nameof(TimeZone)]);
    }
}
