using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Supplier : SoftDeletableEntity
{
    private Supplier()
    {
    }

    public int SupplierId { get; private set; }

    public string SupplierName { get; private set; } = null!;

    public string? SupplierPhone { get; private set; }

    public string? SupplierAddress { get; private set; }

    public virtual ICollection<Import> Imports { get; private set; } = new List<Import>();

    public virtual ICollection<Product> Products { get; private set; } = new List<Product>();

    public static Supplier Create(string name, string phone, string address)
    {
        var supplier = new Supplier();
        supplier.Update(name, phone, address);
        return supplier;
    }

    public void Update(string name, string phone, string address)
    {
        SupplierName = Guard.NotBlank(name, nameof(name));
        SupplierPhone = Guard.NotBlank(phone, nameof(phone));
        SupplierAddress = Guard.NotBlank(address, nameof(address));
    }
}
