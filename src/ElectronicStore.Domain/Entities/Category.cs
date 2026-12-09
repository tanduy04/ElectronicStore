using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Category : SoftDeletableEntity
{
    private Category()
    {
    }

    public int CategoryId { get; private set; }

    public string CategoryName { get; private set; } = null!;

    /// <summary>File name of the picture in the category image folder.</summary>
    public string? CategoryImage { get; private set; }

    public bool IsActive { get; private set; }

    public virtual ICollection<Product> Products { get; private set; } = new List<Product>();

    public static Category Create(string name, bool isActive)
    {
        var category = new Category();
        category.Update(name, isActive);
        return category;
    }

    public void Update(string name, bool isActive)
    {
        CategoryName = Guard.NotBlank(name, nameof(name));
        IsActive = isActive;
    }

    public void ChangeImage(string fileName) => CategoryImage = Guard.NotBlank(fileName, nameof(fileName));

    /// <summary>Drops the image and returns its file, if there was one.</summary>
    public string? RemoveImage()
    {
        var removed = CategoryImage;
        CategoryImage = null;
        return removed;
    }
}
