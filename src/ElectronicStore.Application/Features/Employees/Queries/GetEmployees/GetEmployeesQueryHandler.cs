using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Queries.GetEmployees;

internal sealed class GetEmployeesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetEmployeesQuery, PagedList<EmployeeResponse>>
{
    public async Task<PagedList<EmployeeResponse>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var page = await db.Employees
            .OrderByDescending(e => e.EmployeeId)
            .ToRows()
            .ToPagedListAsync(request, cancellationToken);

        return page.Map(row => row.ToResponse(images));
    }
}
