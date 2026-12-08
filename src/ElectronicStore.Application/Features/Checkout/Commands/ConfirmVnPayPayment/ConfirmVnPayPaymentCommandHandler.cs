using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Payments;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Orders;
using ElectronicStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Checkout.Commands.ConfirmVnPayPayment;

internal sealed class ConfirmVnPayPaymentCommandHandler(
    IAppDbContext db,
    IPaymentGateway gateway,
    IEmailService emails,
    TimeProvider clock,
    ILogger<ConfirmVnPayPaymentCommandHandler> logger)
    : IRequestHandler<ConfirmVnPayPaymentCommand, Result<OnlinePaymentResponse>>
{
    public async Task<Result<OnlinePaymentResponse>> Handle(
        ConfirmVnPayPaymentCommand request, CancellationToken cancellationToken)
    {
        var callback = gateway.ReadCallback(request.Query);
        if (!callback.HasSignature)
            return CheckoutErrors.MissingSignature;

        // Anyone can call this URL: without VNPay's signature nothing may change.
        if (!callback.IsSignatureValid)
            return CheckoutErrors.InvalidSignature;

        var order = await db.Orders
            .WithReservations()
            .FirstOrDefaultAsync(o => o.OrderCode == callback.OrderCode, cancellationToken);

        if (order is null)
            return CheckoutErrors.OrderNotFound;

        return callback.IsSuccessful
            ? await ConfirmAsync(order, callback, cancellationToken)
            : await FailAsync(order, cancellationToken);
    }

    private async Task<Result<OnlinePaymentResponse>> ConfirmAsync(
        Order order, PaymentCallback callback, CancellationToken cancellationToken)
    {
        if (!order.IsPaid && !order.IsPending)
            return CheckoutErrors.PaymentClosed;

        if (order.ConfirmOnlinePayment(callback.TransactionCode, clock.GetLocalNow().DateTime))
        {
            await db.SaveChangesAsync(cancellationToken);
            await emails.NotifyCreatedAsync(order, logger, cancellationToken);
        }

        return order.ToOnlinePaymentResponse();
    }

    /// <summary>The order gives back its stock, points and voucher, once.</summary>
    private async Task<Result<OnlinePaymentResponse>> FailAsync(Order order, CancellationToken cancellationToken)
    {
        if (order.MarkPaymentFailed(await db.FindVoucherOfAsync(order, cancellationToken)))
            await db.SaveChangesAsync(cancellationToken);

        return CheckoutErrors.PaymentFailed;
    }
}
