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

    // Checkout still takes sold units off directly; this turns private when Checkout becomes a use case.
    public int Quantity { get; set; }

    public virtual FlashSale FlashSale { get; private set; } = null!;

    public virtual Product Product { get; private set; } = null!;

    internal static FlashSaleItem Create(int productId, decimal sellPrice, int quantity)
    {
        var item = new FlashSaleItem { ProductId = productId };
        item.Update(sellPrice, quantity);
        return item;
    }

    public void Update(decimal sellPrice, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sellPrice, nameof(sellPrice));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        SellPrice = sellPrice;
        Quantity = quantity;
    }
}
