using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers.Queries.SearchCustomers;

internal sealed class SearchCustomersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchCustomersQuery, Result<IReadOnlyList<CustomerResponse>>>
{
    public async Task<Result<IReadOnlyList<CustomerResponse>>> Handle(
        SearchCustomersQuery request, CancellationToken cancellationToken)
    {
        var rows = await db.Customers
            .Where(c => c.Phone.Contains(request.Phone!))
            .OrderByDescending(c => c.CustomerId)
            .ToRows()
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
            return CustomerErrors.NoMatch;

        return rows.Select(row => row.ToResponse(images)).ToList();
    }
}
