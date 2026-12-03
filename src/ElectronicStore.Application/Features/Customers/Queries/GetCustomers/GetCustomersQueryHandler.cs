using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.GetCustomers;

internal sealed class GetCustomersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetCustomersQuery, PageResponse<CustomerResponse>>
{
    public async Task<PageResponse<CustomerResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var page = await db.Customers
            .OrderByDescending(c => c.CustomerId)
            .ToRows()
            .ToPagedListAsync(request, cancellationToken);

        return PageResponse<CustomerResponse>.From(page.Map(row => row.ToResponse(images)));
    }
}
