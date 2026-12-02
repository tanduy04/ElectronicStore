using System.Linq.Expressions;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.FlashSales;

internal static class FlashSaleRules
{
    /// <summary>
    /// An item is on sale today, inside the sale hours (shop local time), while at least
    /// <paramref name="quantity"/> units are left at the sale price.
    /// </summary>
    public static Expression<Func<FlashSaleItem, bool>> OnSaleAt(DateTime localNow, int quantity = 1)
    {
        var today = DateOnly.FromDateTime(localNow);
        var time = TimeOnly.FromDateTime(localNow);

        return item => item.FlashSale.DateSale == today
                       && item.FlashSale.StartTime <= time
                       && item.FlashSale.EndTime >= time
                       && item.Quantity >= quantity;
    }
}
