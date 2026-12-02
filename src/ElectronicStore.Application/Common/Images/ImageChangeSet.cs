using ElectronicStore.Application.Abstractions.Storage;

namespace ElectronicStore.Application.Common.Images;

/// <summary>
/// Image files added and replaced while changing one entity. Added files are stored right away;
/// replaced files are only deleted once the change is saved.
/// </summary>
public sealed class ImageChangeSet(IImageStorage storage, ImageFolder folder)
{
    private readonly List<string> _added = [];
    private readonly List<string> _replaced = [];

    /// <summary>Stores the image under a new name and returns that name.</summary>
    public async Task<string> AddAsync(ImageUpload image, CancellationToken cancellationToken)
    {
        var fileName = await storage.SaveAsync(image, folder, cancellationToken);
        _added.Add(fileName);
        return fileName;
    }

    public async Task<IReadOnlyList<string>> AddAsync(
        IEnumerable<ImageUpload> images, CancellationToken cancellationToken)
    {
        var fileNames = new List<string>();
        foreach (var image in images)
            fileNames.Add(await AddAsync(image, cancellationToken));

        return fileNames;
    }

    /// <summary>Marks a file as no longer used; a null name is ignored.</summary>
    public void Replace(string? fileName)
    {
        if (fileName is not null)
            _replaced.Add(fileName);
    }

    public void Replace(IEnumerable<string> fileNames) => _replaced.AddRange(fileNames);

    internal void DeleteAdded() => Delete(_added);

    internal void DeleteReplaced() => Delete(_replaced);

    private void Delete(IEnumerable<string> fileNames)
    {
        foreach (var fileName in fileNames)
            storage.Delete(folder, fileName);
    }
}
