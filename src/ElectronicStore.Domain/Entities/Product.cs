using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Product : SoftDeletableEntity
{
    private Product()
    {
    }

    public int ProductId { get; private set; }

    public string ProductName { get; private set; } = null!;

    /// <summary>Specifications as a JSON object of name/value pairs.</summary>
    public string Description { get; private set; } = null!;

    /// <summary>Warranty in months.</summary>
    public int Maintenance { get; private set; }

    public decimal CostPrice { get; private set; }

    public decimal OriginalPrice { get; private set; }

    public decimal SellPrice { get; private set; }

    /// <summary>Changes on every save; a save based on an older copy fails instead of overwriting stock.</summary>
    [AuditIgnore]
    public byte[] RowVersion { get; private set; } = [];

    public int StockQuantity { get; private set; }

    public int CategoryId { get; private set; }

    public int ManufactureYear { get; private set; }

    public int? SupplierId { get; private set; }

    public int BrandId { get; private set; }

    public bool IsActive { get; private set; }

    public virtual Brand Brand { get; private set; } = null!;

    public virtual ICollection<Cart> Carts { get; private set; } = new List<Cart>();

    public virtual Category Category { get; private set; } = null!;

    public virtual ICollection<FavoriteProduct> FavoriteProducts { get; private set; } = new List<FavoriteProduct>();

    public virtual ICollection<FlashSaleItem> FlashSaleItems { get; private set; } = new List<FlashSaleItem>();

    public virtual ICollection<ImportDetail> ImportDetails { get; private set; } = new List<ImportDetail>();

    public virtual ICollection<OrderDetail> OrderDetails { get; private set; } = new List<OrderDetail>();

    public virtual ICollection<ProductImage> ProductImages { get; private set; } = new List<ProductImage>();

    public virtual ICollection<ProductReview> ProductReviews { get; private set; } = new List<ProductReview>();

    public virtual Supplier? Supplier { get; private set; }

    /// <summary>Whether <paramref name="quantity"/> units can be taken from stock right now.</summary>
    public bool HasInStock(int quantity) => StockQuantity >= quantity;

    /// <summary>Sold units leave stock; selling more than is in stock is a programming error.</summary>
    public void TakeFromStock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        if (!HasInStock(quantity))
            throw new InvalidOperationException($"Only {StockQuantity} units of product {ProductId} are in stock.");

        StockQuantity -= quantity;
    }

    /// <summary>Delivered or returned goods go into stock.</summary>
    public void Restock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        StockQuantity += quantity;
    }

    public static Product Create(ProductDetails details)
    {
        var product = new Product();
        product.Update(details);
        return product;
    }

    public void Update(ProductDetails details)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(details.Maintenance, nameof(details.Maintenance));
        ArgumentOutOfRangeException.ThrowIfNegative(details.CostPrice, nameof(details.CostPrice));
        ArgumentOutOfRangeException.ThrowIfNegative(details.OriginalPrice, nameof(details.OriginalPrice));
        ArgumentOutOfRangeException.ThrowIfNegative(details.SellPrice, nameof(details.SellPrice));
        ArgumentOutOfRangeException.ThrowIfNegative(details.StockQuantity, nameof(details.StockQuantity));

        ProductName = Guard.NotBlank(details.Name, nameof(details.Name));
        Description = Guard.NotBlank(details.Description, nameof(details.Description));
        Maintenance = details.Maintenance;
        CostPrice = details.CostPrice;
        SellPrice = details.SellPrice;
        OriginalPrice = details.OriginalPrice > 0 ? details.OriginalPrice : details.SellPrice;
        StockQuantity = details.StockQuantity;
        CategoryId = details.CategoryId;
        BrandId = details.BrandId;
        SupplierId = details.SupplierId;
        ManufactureYear = details.ManufactureYear;
        IsActive = details.IsActive;
    }

    /// <summary>Makes the file the main image and returns the file it replaces, if any.</summary>
    public string? ChangeMainImage(string fileName)
    {
        var current = ProductImages.FirstOrDefault(image => image.ImageMain);
        if (current is not null)
            ProductImages.Remove(current);

        ProductImages.Add(ProductImage.Create(fileName, isMain: true));
        return current?.UrlProductImage;
    }

    /// <summary>Swaps every sub image for the given files and returns the files no longer used.</summary>
    public IReadOnlyList<string> ReplaceSubImages(IEnumerable<string> fileNames)
    {
        var current = ProductImages.Where(image => !image.ImageMain).ToList();
        foreach (var image in current)
            ProductImages.Remove(image);

        foreach (var fileName in fileNames)
            ProductImages.Add(ProductImage.Create(fileName, isMain: false));

        return current.Select(image => image.UrlProductImage).ToList();
    }

    /// <summary>Drops every image, main and sub, and returns their files. Needs <see cref="ProductImages"/> loaded.</summary>
    public IReadOnlyList<string> RemoveImages()
    {
        var removed = ProductImages.Select(image => image.UrlProductImage).ToList();
        ProductImages.Clear();
        return removed;
    }
}
