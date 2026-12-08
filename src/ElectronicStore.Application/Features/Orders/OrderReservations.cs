using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders;

internal static class OrderReservations
{
    /// <summary>
    /// An order with what it reserved loaded, so it can give it back: lines with their products,
    /// payments, and the customer with their account.
    /// </summary>
    public static IQueryable<Order> WithReservations(this IQueryable<Order> orders) => orders
        // Goods of products deleted since the order still go back to stock.
        .IgnoreQueryFilters()
        .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
        .Include(o => o.Payments)
        .Include(o => o.Customer).ThenInclude(c => c.Account)
        .AsSplitQuery();

    /// <summary>The voucher the order used, even if it was deleted since, or null.</summary>
    public static async Task<Voucher?> FindVoucherOfAsync(
        this IAppDbContext db, Order order, CancellationToken cancellationToken) =>
        order.VoucherCode is null
            ? null
            : await db.Vouchers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.VoucherCode == order.VoucherCode, cancellationToken);
}
