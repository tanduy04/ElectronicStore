using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Orders.Commands.UpdateOrderStatus;

internal sealed class UpdateOrderStatusCommandHandler(
    IAppDbContext db, IEmailService emails, ILogger<UpdateOrderStatusCommandHandler> logger)
    : IRequestHandler<UpdateOrderStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Payments)
            .Include(o => o.Customer).ThenInclude(c => c.Account)
            .FirstOrDefaultAsync(o => o.OrderCode == request.OrderCode, cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        var next = request.NewStatus!.Value;
        if (!order.CanMoveTo(next))
            return OrderErrors.InvalidTransition(order.Status, next);

        order.MoveTo(next);
        await db.SaveChangesAsync(cancellationToken);

        await emails.NotifyStatusAsync(order, logger, cancellationToken);
        return Result.Success();
    }
}
