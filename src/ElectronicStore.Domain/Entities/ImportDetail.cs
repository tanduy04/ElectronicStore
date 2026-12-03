namespace ElectronicStore.Domain.Entities;

public class ImportDetail
{
    private ImportDetail()
    {
    }

    public int ImportDetailId { get; private set; }

    public int ImportId { get; private set; }

    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal CostPrice { get; private set; }

    /// <summary>Quantity times cost price, computed by the database.</summary>
    public decimal? TotalPrice { get; private set; }

    public virtual Import Import { get; private set; } = null!;

    public virtual Product Product { get; private set; } = null!;

    internal static ImportDetail Create(int productId, int quantity, decimal costPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));
        ArgumentOutOfRangeException.ThrowIfNegative(costPrice, nameof(costPrice));

        return new ImportDetail { ProductId = productId, Quantity = quantity, CostPrice = costPrice };
    }
}
