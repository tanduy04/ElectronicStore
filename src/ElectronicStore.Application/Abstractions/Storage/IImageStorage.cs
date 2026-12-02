namespace ElectronicStore.Application.Abstractions.Storage;

public interface IImageStorage
{
    /// <summary>Stores the image under a new unique name and returns that name.</summary>
    Task<string> SaveAsync(ImageUpload image, ImageFolder folder, CancellationToken cancellationToken);

    /// <summary>Removes the file; a missing file or a null name is ignored.</summary>
    void Delete(ImageFolder folder, string? fileName);

    /// <summary>Public URL of a stored image.</summary>
    string GetUrl(ImageFolder folder, string? fileName);
}
