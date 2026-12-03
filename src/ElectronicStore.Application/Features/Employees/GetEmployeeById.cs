using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

public sealed record GetEmployeeByIdQuery(int EmployeeId) : IRequest<Result<EmployeeResponse>>;

internal sealed class GetEmployeeByIdQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeResponse>>
{
    public async Task<Result<EmployeeResponse>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var row = await db.Employees
            .Where(e => e.EmployeeId == request.EmployeeId)
            .ToRows()
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? EmployeeErrors.NotFound : row.ToResponse(images);
    }
}
