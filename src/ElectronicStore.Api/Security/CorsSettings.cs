using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Api.Security;

public sealed class CorsSettings
{
    public const string SectionName = "Cors";

    /// <summary>Websites allowed to call the API from a browser, e.g. <c>https://dienmayxanhvip.io.vn</c>.</summary>
    [Required, MinLength(1)]
    public string[] AllowedOrigins { get; init; } = [];
}
