using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

public sealed record GetMyEmployeeProfileQuery : IRequest<Result<EmployeeProfileResponse>>;

internal sealed class GetMyEmployeeProfileQueryHandler(IAppDbContext db, ICurrentUser user, IImageStorage images)
    : IRequestHandler<GetMyEmployeeProfileQuery, Result<EmployeeProfileResponse>>
{
    public async Task<Result<EmployeeProfileResponse>> Handle(
        GetMyEmployeeProfileQuery request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var row = await db.Employees
            .Where(e => e.AccountId == accountId)
            .ToRows()
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? EmployeeErrors.NotFound : row.ToProfileResponse(images);
    }
}
