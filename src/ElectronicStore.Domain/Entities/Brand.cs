using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Brand : SoftDeletableEntity
{
    private Brand()
    {
    }

    public int BrandId { get; private set; }

    public string BrandName { get; private set; } = null!;

    /// <summary>File name of the logo in the brand image folder.</summary>
    public string? BrandImage { get; private set; }

    public bool IsActive { get; private set; }

    public virtual ICollection<Product> Products { get; private set; } = new List<Product>();

    public static Brand Create(string name, bool isActive)
    {
        var brand = new Brand();
        brand.Update(name, isActive);
        return brand;
    }

    public void Update(string name, bool isActive)
    {
        BrandName = Guard.NotBlank(name, nameof(name));
        IsActive = isActive;
    }

    public void ChangeImage(string fileName) => BrandImage = Guard.NotBlank(fileName, nameof(fileName));

    /// <summary>Drops the image and returns its file, if there was one.</summary>
    public string? RemoveImage()
    {
        var removed = BrandImage;
        BrandImage = null;
        return removed;
    }
}
