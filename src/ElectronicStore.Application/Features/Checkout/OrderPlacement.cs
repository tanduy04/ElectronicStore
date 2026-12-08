using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.FlashSales;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Checkout;

/// <summary>What a checkout asks for.</summary>
internal sealed record OrderDraft(
    Customer Customer,
    OrderRecipient Recipient,
    PaymentMethod Method,
    IReadOnlyList<CheckoutLine> Lines,
    string? VoucherCode,
    bool UsePoints);

internal static class OrderPlacement
{
    /// <summary>
    /// Builds the order and adds it to the context, nothing saved yet. Stock, flash sale units, the voucher and
    /// the points are taken in the same save as the order. Every check runs before anything changes.
    /// </summary>
    public static async Task<Result<Order>> PlaceOrderAsync(
        this IAppDbContext db, OrderDraft draft, DateTime now, CancellationToken cancellationToken)
    {
        if (draft.Lines.Count == 0)
            return CheckoutErrors.EmptyCart;

        var productIds = draft.Lines.Select(l => l.ProductId).ToList();
        var products = await db.Products
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId, cancellationToken);

        foreach (var line in draft.Lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product) || !product.IsActive)
                return CheckoutErrors.ProductUnavailable(line.ProductId);

            if (!product.HasInStock(line.Quantity))
                return CheckoutErrors.OutOfStock(product.ProductName);
        }

        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(draft.VoucherCode))
        {
            var found = await db.FindUsableVoucherAsync(
                draft.VoucherCode, draft.Customer.CustomerId, now, cancellationToken);
            if (found.IsFailure)
                return found.Error;

            voucher = found.Value;
        }

        if (draft.UsePoints && draft.Customer.Point <= 0)
            return CheckoutErrors.NoPoints;

        var saleItems = await db.FlashSaleItems
            .Where(FlashSaleRules.OnSaleAt(now))
            .Where(i => productIds.Contains(i.ProductId))
            .ToListAsync(cancellationToken);

        var code = await DailyCodes.NextAsync(db.Orders.Select(o => o.OrderCode), now, cancellationToken);
        var order = Order.Place(code, draft.Customer, draft.Recipient, draft.Method, now);

        foreach (var line in draft.Lines)
        {
            var product = products[line.ProductId];

            // The sale price only applies while the sale has enough units left for the whole line.
            var sale = saleItems.FirstOrDefault(i => i.ProductId == line.ProductId && i.Quantity >= line.Quantity);
            sale?.Sell(line.Quantity);

            order.AddLine(product, line.Quantity, sale?.SellPrice ?? product.SellPrice);
        }

        if (voucher is not null)
            order.ApplyVoucher(voucher);

        if (draft.UsePoints)
            order.RedeemPoints();

        order.Submit();
        db.Orders.Add(order);
        return order;
    }
}
