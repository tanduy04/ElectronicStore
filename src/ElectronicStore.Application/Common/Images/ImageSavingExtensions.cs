using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;

namespace ElectronicStore.Application.Common.Images;

internal static class ImageSavingExtensions
{
    /// <summary>
    /// Saves the changes together with an optional new image. The file that ends up unused is
    /// removed: the new one when the database rejects the change, otherwise the replaced one.
    /// </summary>
    /// <param name="setImage">Stores the new file name on the entity.</param>
    public static async Task SaveChangesWithImageAsync(
        this IAppDbContext db,
        IImageStorage storage,
        ImageFolder folder,
        ImageUpload? newImage,
        string? currentImage,
        Action<string> setImage,
        CancellationToken cancellationToken)
    {
        if (newImage is null)
        {
            await db.SaveChangesAsync(cancellationToken);
            return;
        }

        var fileName = await storage.SaveAsync(newImage, folder, cancellationToken);
        setImage(fileName);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            storage.Delete(folder, fileName);
            throw;
        }

        storage.Delete(folder, currentImage);
    }
}
