using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Employees;

/// <summary>Employees whose phone number contains <paramref name="Phone"/>.</summary>
public sealed record SearchEmployeesQuery(string? Phone) : IRequest<Result<IReadOnlyList<EmployeeResponse>>>;

internal sealed class SearchEmployeesQueryValidator : AbstractValidator<SearchEmployeesQuery>
{
    public SearchEmployeesQueryValidator() =>
        RuleFor(q => q.Phone).NotEmpty().WithMessage("Phone number is required.");
}

internal sealed class SearchEmployeesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchEmployeesQuery, Result<IReadOnlyList<EmployeeResponse>>>
{
    public async Task<Result<IReadOnlyList<EmployeeResponse>>> Handle(
        SearchEmployeesQuery request, CancellationToken cancellationToken)
    {
        var rows = await db.Employees
            .Where(e => e.Phone != null && e.Phone.Contains(request.Phone!))
            .OrderByDescending(e => e.EmployeeId)
            .ToRows()
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
            return EmployeeErrors.NoMatch;

        return rows.Select(row => row.ToResponse(images)).ToList();
    }
}
