
namespace ElectronicStore.Domain.Entities;

public class ProductImage
{
    public int ImageId { get; set; }

    public int ProductId { get; set; }

    public string UrlProductImage { get; set; } = null!;

    public bool ImageMain { get; set; }

    public virtual Product Product { get; set; } = null!;
}
