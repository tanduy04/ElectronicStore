using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Commands.UpdateOrderStatus;

internal sealed class UpdateOrderStatusCommandHandler(
    IAppDbContext db)
    : IRequestHandler<UpdateOrderStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Payments)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderCode == request.OrderCode, cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        var next = request.NewStatus!.Value;
        if (!order.CanMoveTo(next))
            return OrderErrors.InvalidTransition(order.Status, next);

        order.MoveTo(next);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
