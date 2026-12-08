using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Features.Checkout;

/// <summary>An order placed with cash on delivery.</summary>
public sealed record PlacedOrderResponse(string OrderCode, decimal Total, decimal DiscountVoucher, decimal DiscountPoint);

/// <summary>Either the placed order (cash on delivery) or where to pay for it online.</summary>
public sealed record GuestCheckoutResponse(PlacedOrderResponse? Order, string? PaymentUrl);

/// <summary>An order paid online.</summary>
public sealed record OnlinePaymentResponse(
    string OrderCode,
    decimal TotalAmount,
    OrderStatus Status,
    decimal? DiscountVoucher,
    bool? UsePoint,
    decimal? DiscountPoint,
    PaymentMethod PaymentMethod,
    string? TransactionCode,
    DateTime? PaymentDate);

internal static class CheckoutResponseMappings
{
    public static PlacedOrderResponse ToPlacedResponse(this Order order) => new(
        order.OrderCode,
        order.TotalAmount,
        order.DiscountVoucher.GetValueOrDefault(),
        order.DiscountPoint.GetValueOrDefault());

    /// <summary>Needs the order's payments loaded.</summary>
    public static OnlinePaymentResponse ToOnlinePaymentResponse(this Order order)
    {
        var payment = order.Payments.First(p => p.Status == PaymentStatus.Paid);
        return new OnlinePaymentResponse(
            order.OrderCode,
            order.TotalAmount,
            order.Status,
            order.DiscountVoucher,
            order.UsePoint,
            order.DiscountPoint,
            order.PaymentMethod,
            payment.TransactionCode,
            payment.PaymentDate);
    }
}
