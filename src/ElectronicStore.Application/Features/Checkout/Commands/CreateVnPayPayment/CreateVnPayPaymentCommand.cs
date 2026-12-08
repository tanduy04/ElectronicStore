using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.CreateVnPayPayment;

/// <summary>
/// Orders everything in the member's cart and returns where to pay for it with VNPay. Stock, voucher and points
/// stay reserved until VNPay reports back.
/// </summary>
public sealed record CreateVnPayPaymentCommand(
    string? FullName, string? PhoneNumber, string? Address, string? VoucherCode, bool? UsePoint, string? ClientIp = null)
    : IRequest<Result<string>>, ICheckoutInput;
