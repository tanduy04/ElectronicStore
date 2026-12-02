using ElectronicStore.Application.Abstractions.Storage;

namespace ElectronicStore.Api.Common;

public static class FormFileExtensions
{
    /// <summary>Hands an uploaded file to the application layer without exposing ASP.NET types.</summary>
    public static ImageUpload? ToImageUpload(this IFormFile? file) =>
        file is null ? null : new ImageUpload(file.FileName, file.Length, file.OpenReadStream);

    public static IReadOnlyList<ImageUpload> ToImageUploads(this IEnumerable<IFormFile>? files) =>
        files?.Select(file => file.ToImageUpload()!).ToList() ?? [];
}
