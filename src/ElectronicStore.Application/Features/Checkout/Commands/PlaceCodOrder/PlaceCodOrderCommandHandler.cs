using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using MediatR;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceCodOrder;

internal sealed class PlaceCodOrderCommandHandler(
    IAppDbContext db,
    ICurrentUser user,
    TimeProvider clock)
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
        return placed.Value.ToPlacedResponse();
    }
}
