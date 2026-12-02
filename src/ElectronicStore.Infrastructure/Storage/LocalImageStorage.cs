using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Infrastructure.Options;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Storage;

/// <summary>Keeps uploaded images under wwwroot, where the static file middleware serves them.</summary>
internal sealed class LocalImageStorage(
    IWebHostEnvironment environment,
    IOptions<ImageSettings> imageSettings,
    IOptions<AppSettings> appSettings) : IImageStorage
{
    private readonly string _webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");

    public async Task<string> SaveAsync(ImageUpload image, ImageFolder folder, CancellationToken cancellationToken)
    {
        var directory = GetDirectory(folder);
        Directory.CreateDirectory(directory);

        // A fresh name per upload: no clashes, no user input in paths, no stale browser caches.
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(image.FileName).ToLowerInvariant()}";
        var fullPath = Path.Combine(directory, fileName);

        try
        {
            await using var source = image.OpenReadStream();
            await using var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await source.CopyToAsync(target, cancellationToken);
        }
        catch
        {
            File.Delete(fullPath);
            throw;
        }

        return fileName;
    }

    public void Delete(ImageFolder folder, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        // Names come from the database; strip any directory part so nothing outside the folder is touched.
        File.Delete(Path.Combine(GetDirectory(folder), Path.GetFileName(fileName)));
    }

    public string GetUrl(ImageFolder folder, string? fileName) =>
        $"{appSettings.Value.BaseUrl}{GetRelativePath(folder)}{fileName}";

    private string GetDirectory(ImageFolder folder) => Path.Combine(_webRoot, GetRelativePath(folder));

    private string GetRelativePath(ImageFolder folder)
    {
        var settings = imageSettings.Value;

        return folder switch
        {
            ImageFolder.Brands => settings.BrandPath,
            ImageFolder.Categories => settings.CategoryPath,
            ImageFolder.Banners => settings.BannerPath,
            ImageFolder.Products => settings.ProductPath,
            ImageFolder.Avatars => settings.AccountPath,
            _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, "Unknown image folder.")
        };
    }
}
