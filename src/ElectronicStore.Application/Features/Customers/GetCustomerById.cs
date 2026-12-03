using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>Staff see any customer; a customer sees only their own record.</summary>
public sealed record GetCustomerByIdQuery(int CustomerId) : IRequest<Result<CustomerDetailResponse>>;

internal sealed class GetCustomerByIdQueryHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDetailResponse>>
{
    public async Task<Result<CustomerDetailResponse>> Handle(
        GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customers = db.Customers.Where(c => c.CustomerId == request.CustomerId);

        // Narrowed to the caller's own record, so other ids are refused without revealing whether they exist.
        var isCustomer = user.IsInRole(RoleNames.Customer);
        if (isCustomer)
        {
            var accountId = user.GetRequiredAccountId();
            customers = customers.Where(c => c.AccountId == accountId);
        }

        var row = await customers.ToRows().FirstOrDefaultAsync(cancellationToken);
        if (row is null)
            return isCustomer ? CustomerErrors.NotYours : CustomerErrors.NotFound;

        return row.ToDetailResponse(images);
    }
}
