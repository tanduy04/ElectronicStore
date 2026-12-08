using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceCodOrder;

/// <summary>Orders everything in the member's cart, paid in cash on delivery.</summary>
public sealed record PlaceCodOrderCommand(
    string? FullName, string? PhoneNumber, string? Address, string? VoucherCode, bool? UsePoint)
    : IRequest<Result<PlacedOrderResponse>>, ICheckoutInput;
