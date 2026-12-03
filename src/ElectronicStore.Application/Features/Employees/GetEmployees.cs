using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Employees;

/// <summary>Employees and admins, newest first.</summary>
public sealed record GetEmployeesQuery(int Page, int PageSize) : IRequest<PageResponse<EmployeeResponse>>, IPagedQuery;

internal sealed class GetEmployeesQueryValidator : AbstractValidator<GetEmployeesQuery>
{
    public GetEmployeesQueryValidator() => Include(new PagedQueryValidator());
}

internal sealed class GetEmployeesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetEmployeesQuery, PageResponse<EmployeeResponse>>
{
    public async Task<PageResponse<EmployeeResponse>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var page = await db.Employees
            .OrderByDescending(e => e.EmployeeId)
            .ToRows()
            .ToPagedListAsync(request, cancellationToken);

        return PageResponse<EmployeeResponse>.From(page.Map(row => row.ToResponse(images)));
    }
}
