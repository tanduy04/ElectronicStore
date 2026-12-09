using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>A product in a flash sale, with its sale price and the units left at that price.</summary>
public class FlashSaleItem
{
    private FlashSaleItem()
    {
    }

    public int ItemId { get; private set; }

    public int FlashSaleId { get; private set; }

    public int ProductId { get; private set; }

    public decimal SellPrice { get; private set; }

    /// <summary>Changes on every save; a save based on an older copy fails instead of overwriting stock.</summary>
    [AuditIgnore]
    public byte[] RowVersion { get; private set; } = [];

    public int Quantity { get; private set; }

    public virtual FlashSale FlashSale { get; private set; } = null!;

    public virtual Product Product { get; private set; } = null!;

    internal static FlashSaleItem Create(int productId, decimal sellPrice, int quantity)
    {
        var item = new FlashSaleItem { ProductId = productId };
        item.Update(sellPrice, quantity);
        return item;
    }

    /// <summary>Units sold at the sale price leave the sale.</summary>
    public void Sell(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        if (quantity > Quantity)
            throw new InvalidOperationException($"Only {Quantity} units are left at the sale price.");

        Quantity -= quantity;
    }

    public void Update(decimal sellPrice, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sellPrice, nameof(sellPrice));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        SellPrice = sellPrice;
        Quantity = quantity;
    }
}
