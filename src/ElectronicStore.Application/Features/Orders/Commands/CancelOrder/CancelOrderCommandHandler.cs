using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Commands.CancelOrder;

internal sealed class CancelOrderCommandHandler(
    IAppDbContext db, ICurrentUser user)
    : IRequestHandler<CancelOrderCommand, Result>
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var orders = db.Orders.WithReservations().Where(o => o.OrderCode == request.OrderCode);

        if (user.IsInRole(RoleNames.Customer))
        {
            var accountId = user.GetRequiredAccountId();
            orders = orders.Where(o => o.Customer.AccountId == accountId);
        }

        var order = await orders.FirstOrDefaultAsync(cancellationToken);
        if (order is null)
            return OrderErrors.NotFound;

        if (!order.IsPending)
            return OrderErrors.NotPending;

        order.Cancel(await db.FindVoucherOfAsync(order, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
