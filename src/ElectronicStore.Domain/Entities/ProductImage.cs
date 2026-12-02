using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>A picture of a product; created and removed only through <see cref="Product"/>.</summary>
public class ProductImage
{
    private ProductImage()
    {
    }

    public int ImageId { get; private set; }

    public int ProductId { get; private set; }

    /// <summary>File name in the product image folder (not a URL, despite the name).</summary>
    public string UrlProductImage { get; private set; } = null!;

    public bool ImageMain { get; private set; }

    public virtual Product Product { get; private set; } = null!;

    internal static ProductImage Create(string fileName, bool isMain) => new()
    {
        UrlProductImage = Guard.NotBlank(fileName, nameof(fileName)),
        ImageMain = isMain
    };
}
