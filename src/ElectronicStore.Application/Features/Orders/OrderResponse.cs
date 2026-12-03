using System.Linq.Expressions;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Features.Orders;

public sealed record OrderResponse(
    string OrderCode,
    DateTime OrderDate,
    decimal? DiscountByVoucher,
    decimal? DiscountByPoint,
    PaymentStatus? PaymentStatus,
    decimal TotalAmount,
    OrderStatus Status,
    string ShippingAddress,
    string PhoneNumber,
    PaymentMethod PaymentMethod,
    string CustomerName,
    IReadOnlyList<OrderDetailResponse> OrderDetails);

public sealed record OrderDetailResponse(
    int OrderDetailId, string ProductName, string? ProductImage, int Quantity, decimal Price);

internal sealed record OrderRow(
    string OrderCode,
    DateTime OrderDate,
    decimal? DiscountVoucher,
    decimal? DiscountPoint,
    PaymentStatus? PaymentStatus,
    decimal TotalAmount,
    OrderStatus Status,
    string ShippingAddress,
    string PhoneNumber,
    PaymentMethod PaymentMethod,
    string FullName,
    IReadOnlyList<OrderDetailRow> Lines);

internal sealed record OrderDetailRow(
    int OrderDetailId, string ProductName, string? MainImage, int Quantity, decimal UnitPrice);

internal static class OrderMappings
{
    /// <summary>One query per page of orders, lines and main images included.</summary>
    public static readonly Expression<Func<Order, OrderRow>> ToRow = o => new OrderRow(
        o.OrderCode,
        o.OrderDate,
        o.DiscountVoucher,
        o.DiscountPoint,
        o.Payments.Select(p => (PaymentStatus?)p.Status).FirstOrDefault(),
        o.TotalAmount,
        o.Status,
        o.ShippingAddress,
        o.PhoneNumber,
        o.PaymentMethod,
        o.FullName,
        o.OrderDetails
            .Select(d => new OrderDetailRow(
                d.OrderDetailId,
                d.Product.ProductName,
                d.Product.ProductImages.Where(i => i.ImageMain).Select(i => i.UrlProductImage).FirstOrDefault(),
                d.Quantity,
                d.UnitPrice))
            .ToList());

    public static OrderResponse ToResponse(this OrderRow row, IImageStorage images) => new(
        row.OrderCode,
        row.OrderDate,
        row.DiscountVoucher,
        row.DiscountPoint,
        row.PaymentStatus,
        row.TotalAmount,
        row.Status,
        row.ShippingAddress,
        row.PhoneNumber,
        row.PaymentMethod,
        row.FullName,
        row.Lines
            .Select(l => new OrderDetailResponse(
                l.OrderDetailId,
                l.ProductName,
                l.MainImage is null ? null : images.GetUrl(ImageFolder.Products, l.MainImage),
                l.Quantity,
                l.UnitPrice))
            .ToList());
}

internal static class OrderErrors
{
    public static readonly Error NotFound = Error.NotFound("Order.NotFound", "Order not found");

    public static readonly Error CustomerNotFound = Error.NotFound("Order.CustomerNotFound", "Customer not found");

    public static readonly Error NotPending =
        Error.Conflict("Order.NotPending", "Only orders with 'Pending' status can be cancelled");

    public static readonly Error NotRefundable =
        Error.Conflict("Order.NotRefundable", "Only cancelled orders that were paid can be refunded");

    public static Error InvalidTransition(OrderStatus from, OrderStatus to) =>
        Error.Conflict("Order.InvalidTransition", $"Cannot change status from {from} to {to} directly");
}
