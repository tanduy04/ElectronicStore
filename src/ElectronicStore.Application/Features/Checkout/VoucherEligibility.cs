using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Checkout;

internal static class VoucherEligibility
{
    /// <summary>
    /// The voucher behind <paramref name="code"/> if the customer may use it now: each customer uses a voucher once,
    /// not counting orders that were cancelled or never paid, which gave it back.
    /// </summary>
    public static async Task<Result<Voucher>> FindUsableVoucherAsync(
        this IAppDbContext db, string code, int? customerId, DateTime now, CancellationToken cancellationToken)
    {
        var usedBefore = customerId is { } id && await db.Orders.AnyAsync(o =>
            o.CustomerId == id
            && o.VoucherCode == code
            && o.Status != OrderStatus.Cancelled
            && o.Status != OrderStatus.UnPaid, cancellationToken);

        if (usedBefore)
            return CheckoutErrors.VoucherUsed;

        var voucher = await db.Vouchers.FirstOrDefaultAsync(v => v.VoucherCode == code, cancellationToken);
        if (voucher is null)
            return CheckoutErrors.VoucherNotFound;

        if (!voucher.IsUsableAt(now))
            return voucher.Quantity is > 0 ? CheckoutErrors.VoucherExpired : CheckoutErrors.VoucherOutOfStock;

        return voucher;
    }
}
