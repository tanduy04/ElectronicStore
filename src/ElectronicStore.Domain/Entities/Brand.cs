using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Brand : SoftDeletableEntity
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public string? BrandImage { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
