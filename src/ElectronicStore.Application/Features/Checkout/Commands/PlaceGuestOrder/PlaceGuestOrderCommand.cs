using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceGuestOrder;

/// <summary>
/// Orders the given products without logging in; the buyer is found or recorded by phone number.
/// <paramref name="Method"/> is "COD" or "VNPAY". Guests cannot spend loyalty points.
/// </summary>
public sealed record PlaceGuestOrderCommand(
    string? FullName,
    string? PhoneNumber,
    string? Address,
    string? VoucherCode,
    IReadOnlyList<CheckoutLine>? Products,
    string? Method,
    string? ClientIp = null) : IRequest<Result<GuestCheckoutResponse>>, ICheckoutInput
{
    public const string CashOnDelivery = "COD";
    public const string VnPay = "VNPAY";
}
