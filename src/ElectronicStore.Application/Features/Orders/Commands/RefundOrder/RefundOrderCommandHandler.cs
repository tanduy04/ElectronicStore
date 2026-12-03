using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Commands.RefundOrder;

internal sealed class RefundOrderCommandHandler(IAppDbContext db) : IRequestHandler<RefundOrderCommand, Result>
{
    public async Task<Result> Handle(RefundOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderCode == request.OrderCode, cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        if (!order.CanBeRefunded)
            return OrderErrors.NotRefundable;

        order.Refund();
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
