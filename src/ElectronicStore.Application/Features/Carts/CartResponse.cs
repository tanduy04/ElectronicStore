using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Carts;

/// <summary>A cart line, priced at the flash sale price when a running sale covers its quantity.</summary>
public sealed record CartItemResponse(
    int CartId, int ProductId, string ProductName, decimal SellPrice, string? MainImage, int Quantity);

internal static class CartErrors
{
    public static readonly Error ProductUnavailable = Error.Validation("Cart.ProductUnavailable", "Product not found");

    public static readonly Error InsufficientStock = Error.Validation("Cart.InsufficientStock", "Insufficient inventory.");

    public static readonly Error ItemNotFound = Error.NotFound("Cart.ItemNotFound", "Product not found in your cart.");
}
