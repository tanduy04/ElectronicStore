namespace ElectronicStore.Domain.Entities;

public class OrderDetail
{
    private OrderDetail()
    {
    }

    public int OrderDetailId { get; private set; }

    public string? OrderCode { get; private set; }

    public int OrderId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    /// <summary>The price paid for one unit, flash sale included.</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Quantity times unit price, computed by the database.</summary>
    public decimal? TotalPrice { get; private set; }

    public virtual Order? OrderCodeNavigation { get; private set; }

    public virtual Product Product { get; private set; } = null!;

    public decimal LineTotal => Quantity * UnitPrice;

    internal static OrderDetail Create(Product product, int quantity, decimal unitPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice, nameof(unitPrice));

        return new OrderDetail
        {
            Product = product,
            ProductId = product.ProductId,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }
}
