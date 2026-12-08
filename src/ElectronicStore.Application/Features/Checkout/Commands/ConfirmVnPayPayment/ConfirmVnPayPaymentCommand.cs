using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.ConfirmVnPayPayment;

/// <summary>
/// What VNPay sends back once the buyer paid or gave up. Only a correctly signed request changes the order;
/// the same success sent again records nothing new.
/// </summary>
public sealed record ConfirmVnPayPaymentCommand(IReadOnlyDictionary<string, string> Query)
    : IRequest<Result<OnlinePaymentResponse>>;
