using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;

namespace ElectronicStore.Application.Common.Images;

internal static class ImageSavingExtensions
{
    /// <summary>
    /// Saves the changes together with the image files they need. The files that end up unused are
    /// removed: the new ones when anything fails, otherwise the replaced ones.
    /// </summary>
    /// <param name="change">Stores new files through the change set and applies them to the entity.</param>
    public static async Task SaveChangesWithImagesAsync(
        this IAppDbContext db,
        IImageStorage storage,
        ImageFolder folder,
        Func<ImageChangeSet, Task> change,
        CancellationToken cancellationToken)
    {
        var files = new ImageChangeSet(storage, folder);

        try
        {
            await change(files);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            files.DeleteAdded();
            throw;
        }

        files.DeleteReplaced();
    }

    /// <summary>Saves the changes with an optional new image that replaces <paramref name="currentImage"/>.</summary>
    /// <param name="setImage">Stores the new file name on the entity.</param>
    public static Task SaveChangesWithImageAsync(
        this IAppDbContext db,
        IImageStorage storage,
        ImageFolder folder,
        ImageUpload? newImage,
        string? currentImage,
        Action<string> setImage,
        CancellationToken cancellationToken) =>
        db.SaveChangesWithImagesAsync(storage, folder, async files =>
        {
            if (newImage is null)
                return;

            setImage(await files.AddAsync(newImage, cancellationToken));
            files.Replace(currentImage);
        }, cancellationToken);
}
