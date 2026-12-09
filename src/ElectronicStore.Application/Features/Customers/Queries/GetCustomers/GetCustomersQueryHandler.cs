using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.GetCustomers;

internal sealed class GetCustomersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetCustomersQuery, PagedList<CustomerResponse>>
{
    public async Task<PagedList<CustomerResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var page = await db.Customers
            .OrderByDescending(c => c.CustomerId)
            .ToRows()
            .ToPagedListAsync(request, cancellationToken);

        return page.Map(row => row.ToResponse(images));
    }
}
