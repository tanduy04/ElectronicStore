using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Queries.GetOrders;

internal sealed class GetOrdersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetOrdersQuery, PagedList<OrderResponse>>
{
    public async Task<PagedList<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        // History: keep showing products deleted after the order.
        var orders = db.Orders.AsNoTracking().IgnoreQueryFilters();

        if (!string.IsNullOrEmpty(request.Status))
        {
            orders = EnumName.TryParse<OrderStatus>(request.Status, out var status, ignoreCase: true)
                ? orders.Where(o => o.Status == status)
                : orders.Where(o => false);
        }

        var page = await orders
            .OrderByDescending(o => o.OrderDate)
            .Select(OrderMappings.ToRow)
            .ToPagedListAsync(request, cancellationToken);

        return page.Map(row => row.ToResponse(images));
    }
}
