using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Checkout;

internal static class CartCheckout
{
    /// <summary>Places an order for everything in the member's cart and empties the cart; nothing saved yet.</summary>
    public static async Task<Result<Order>> PlaceCartOrderAsync(
        this IAppDbContext db,
        int accountId,
        ICheckoutInput input,
        bool usePoints,
        PaymentMethod method,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .Include(c => c.Account)
            .FirstOrDefaultAsync(c => c.AccountId == accountId, cancellationToken);

        if (customer is null)
            return CheckoutErrors.CustomerNotFound;

        var cart = await db.Carts.Where(c => c.CartId == accountId).ToListAsync(cancellationToken);
        var lines = cart.Select(c => new CheckoutLine(c.ProductId, c.Quantity)).ToList();

        var placed = await db.PlaceOrderAsync(
            new OrderDraft(customer, input.ToRecipient(), method, lines, input.VoucherCode, usePoints),
            now,
            cancellationToken);

        if (placed.IsSuccess)
            db.Carts.RemoveRange(cart);

        return placed;
    }
}
