using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Banner : SoftDeletableEntity
{
    private Banner()
    {
    }

    public int BannerId { get; private set; }

    public string? BannerName { get; private set; }

    /// <summary>File name of the picture in the banner image folder (not a URL, despite the name).</summary>
    public string? ImageUrl { get; private set; }

    public static Banner Create(string name)
    {
        var banner = new Banner();
        banner.Rename(name);
        return banner;
    }

    public void Rename(string name) => BannerName = Guard.NotBlank(name, nameof(name));

    public void ChangeImage(string fileName) => ImageUrl = Guard.NotBlank(fileName, nameof(fileName));

    /// <summary>Drops the image and returns its file, if there was one.</summary>
    public string? RemoveImage()
    {
        var removed = ImageUrl;
        ImageUrl = null;
        return removed;
    }
}
