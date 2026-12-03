using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Orders.Commands.CancelOrder;

internal sealed class CancelOrderCommandHandler(
    IAppDbContext db, ICurrentUser user, IEmailService emails, ILogger<CancelOrderCommandHandler> logger)
    : IRequestHandler<CancelOrderCommand, Result>
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var orders = db.Orders
            // Goods of products deleted since the order still go back to stock.
            .IgnoreQueryFilters()
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Include(o => o.Customer).ThenInclude(c => c.Account)
            .AsSplitQuery()
            .Where(o => o.OrderCode == request.OrderCode);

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

        order.Cancel();
        await db.SaveChangesAsync(cancellationToken);

        await emails.NotifyStatusAsync(order, logger, cancellationToken);
        return Result.Success();
    }
}
