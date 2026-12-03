using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Queries.GetMyOrders;

internal sealed class GetMyOrdersQueryHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<GetMyOrdersQuery, Result<IReadOnlyList<OrderResponse>>>
{
    public async Task<Result<IReadOnlyList<OrderResponse>>> Handle(
        GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var customerId = await db.Customers
            .Where(c => c.AccountId == accountId)
            .Select(c => (int?)c.CustomerId)
            .FirstOrDefaultAsync(cancellationToken);

        if (customerId is null)
            return OrderErrors.CustomerNotFound;

        var rows = await db.Orders
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .Select(OrderMappings.ToRow)
            .ToListAsync(cancellationToken);

        return rows.Select(r => r.ToResponse(images)).ToList();
    }
}
