using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>One product line in an account's cart.</summary>
[AuditIgnore]
public class Cart
{
    private Cart()
    {
    }

    /// <summary>The owner's account id: each account has a single cart.</summary>
    public int CartId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public virtual Account CartNavigation { get; private set; } = null!;

    public virtual Product Product { get; private set; } = null!;

    public static Cart Create(int accountId, int productId, int quantity)
    {
        var line = new Cart { CartId = accountId, ProductId = productId };
        line.ChangeQuantity(quantity);
        return line;
    }

    public void Add(int quantity) => ChangeQuantity(Quantity + quantity);

    public void ChangeQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        Quantity = quantity;
    }
}
