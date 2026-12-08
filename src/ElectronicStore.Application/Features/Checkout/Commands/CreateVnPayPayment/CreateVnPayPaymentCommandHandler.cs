using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Payments;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.CreateVnPayPayment;

internal sealed class CreateVnPayPaymentCommandHandler(
    IAppDbContext db, ICurrentUser user, IPaymentGateway gateway, TimeProvider clock)
    : IRequestHandler<CreateVnPayPaymentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateVnPayPaymentCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetLocalNow().DateTime;
        var placed = await db.PlaceCartOrderAsync(
            user.GetRequiredAccountId(), request, request.UsePoint == true, PaymentMethod.VNPay, now, cancellationToken);

        if (placed.IsFailure)
            return placed.Error;

        await db.SaveChangesAsync(cancellationToken);
        return gateway.CreatePaymentUrl(placed.Value.OrderCode, placed.Value.TotalAmount, request.ClientIp ?? "127.0.0.1", now);
    }
}
