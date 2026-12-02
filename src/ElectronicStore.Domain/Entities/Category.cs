using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Category : SoftDeletableEntity
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? CategoryImage { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
