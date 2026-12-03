using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

public sealed record GetMyCustomerProfileQuery : IRequest<Result<CustomerProfileResponse>>;

internal sealed class GetMyCustomerProfileQueryHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<GetMyCustomerProfileQuery, Result<CustomerProfileResponse>>
{
    public async Task<Result<CustomerProfileResponse>> Handle(
        GetMyCustomerProfileQuery request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var row = await db.Customers
            .Where(c => c.AccountId == accountId)
            .ToRows()
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? CustomerErrors.NotFound : row.ToProfileResponse(images);
    }
}
