using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Checkout;

internal static class CheckoutErrors
{
    public static readonly Error EmptyCart = Error.Validation("Checkout.EmptyCart", "Empty cart");

    public static readonly Error CustomerNotFound = Error.NotFound("Checkout.CustomerNotFound", "Customer not found.");

    public static readonly Error NoPoints = Error.Validation("Checkout.NoPoints", "You have no points to use");

    public static readonly Error VoucherUsed = Error.Validation("Checkout.VoucherUsed", "You have used this voucher");

    public static readonly Error VoucherNotFound = Error.NotFound("Checkout.VoucherNotFound", "Voucher not found");

    public static readonly Error VoucherExpired = Error.Validation("Checkout.VoucherExpired", "Voucher has expired.");

    public static readonly Error VoucherOutOfStock =
        Error.Validation("Checkout.VoucherOutOfStock", "Voucher is out of stock");

    public static readonly Error MissingSignature = Error.Validation("Checkout.MissingSignature", "Missing signature");

    public static readonly Error InvalidSignature = Error.Validation("Checkout.InvalidSignature", "Invalid signature");

    public static readonly Error PaymentFailed = Error.Validation("Checkout.PaymentFailed", "Payment failed");

    public static readonly Error OrderNotFound = Error.NotFound("Checkout.OrderNotFound", "Order not found.");

    public static readonly Error PaymentClosed =
        Error.Conflict("Checkout.PaymentClosed", "This order can no longer be paid.");

    public static Error ProductUnavailable(int productId) =>
        Error.Validation("Checkout.ProductUnavailable", $"Product {productId} is not for sale");

    public static Error OutOfStock(string productName) =>
        Error.Validation("Checkout.OutOfStock", $"Product {productName} is out of stock");
}
