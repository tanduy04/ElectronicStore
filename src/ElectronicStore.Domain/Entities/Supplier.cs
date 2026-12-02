using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Supplier : SoftDeletableEntity
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? SupplierPhone { get; set; }

    public string? SupplierAddress { get; set; }

    public virtual ICollection<Import> Imports { get; set; } = new List<Import>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
