using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Orders.Queries.GetOrderByCode;

internal sealed class GetOrderByCodeQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetOrderByCodeQuery, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> Handle(GetOrderByCodeQuery request, CancellationToken cancellationToken)
    {
        var row = await db.Orders
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(o => o.OrderCode == request.OrderCode)
            .Select(OrderMappings.ToRow)
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? OrderErrors.NotFound : row.ToResponse(images);
    }
}
