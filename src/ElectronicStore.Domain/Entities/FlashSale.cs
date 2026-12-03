using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>When a flash sale runs: one day, between two times of the shop's local clock.</summary>
public sealed record FlashSaleSchedule(string? Name, string? Description, DateOnly Date, TimeOnly StartTime, TimeOnly EndTime);

/// <summary>A few hours on one day when some products sell at a lower price, while stock at that price lasts.</summary>
public class FlashSale : SoftDeletableEntity
{
    private FlashSale()
    {
    }

    public int FlashSaleId { get; private set; }

    public string? FlashSaleName { get; private set; }

    public string? Description { get; private set; }

    public DateOnly DateSale { get; private set; }

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public virtual ICollection<FlashSaleItem> FlashSaleItems { get; private set; } = new List<FlashSaleItem>();

    public static FlashSale Create(FlashSaleSchedule schedule)
    {
        var flashSale = new FlashSale();
        flashSale.Reschedule(schedule);
        return flashSale;
    }

    public void Reschedule(FlashSaleSchedule schedule)
    {
        if (schedule.EndTime <= schedule.StartTime)
            throw new ArgumentException("A flash sale must end after it starts.", nameof(schedule));

        FlashSaleName = schedule.Name?.Trim();
        Description = schedule.Description?.Trim();
        DateSale = schedule.Date;
        StartTime = schedule.StartTime;
        EndTime = schedule.EndTime;
    }

    /// <summary>Adds a product at its sale price; each product appears once per sale.</summary>
    /// <remarks>Needs <see cref="FlashSaleItems"/> loaded when the sale already exists.</remarks>
    public FlashSaleItem AddItem(int productId, decimal sellPrice, int quantity)
    {
        if (HasProduct(productId))
            throw new InvalidOperationException($"Product {productId} is already in this flash sale.");

        var item = FlashSaleItem.Create(productId, sellPrice, quantity);
        FlashSaleItems.Add(item);
        return item;
    }

    public bool HasProduct(int productId) => FlashSaleItems.Any(i => i.ProductId == productId);
}
