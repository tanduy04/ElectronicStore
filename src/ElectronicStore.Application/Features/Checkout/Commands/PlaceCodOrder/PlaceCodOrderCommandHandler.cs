using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Orders;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceCodOrder;

internal sealed class PlaceCodOrderCommandHandler(
    IAppDbContext db,
    ICurrentUser user,
    IEmailService emails,
    TimeProvider clock,
    ILogger<PlaceCodOrderCommandHandler> logger)
    : IRequestHandler<PlaceCodOrderCommand, Result<PlacedOrderResponse>>
{
    public async Task<Result<PlacedOrderResponse>> Handle(PlaceCodOrderCommand request, CancellationToken cancellationToken)
    {
        var placed = await db.PlaceCartOrderAsync(
            user.GetRequiredAccountId(),
            request,
            request.UsePoint == true,
            PaymentMethod.COD,
            clock.GetLocalNow().DateTime,
            cancellationToken);

        if (placed.IsFailure)
            return placed.Error;

        await db.SaveChangesAsync(cancellationToken);
        await emails.NotifyCreatedAsync(placed.Value, logger, cancellationToken);
        return placed.Value.ToPlacedResponse();
    }
}
