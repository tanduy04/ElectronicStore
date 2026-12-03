using FluentValidation;

namespace ElectronicStore.Application.Features.Employees.Queries.SearchEmployees;

internal sealed class SearchEmployeesQueryValidator : AbstractValidator<SearchEmployeesQuery>
{
    public SearchEmployeesQueryValidator() =>
        RuleFor(q => q.Phone).NotEmpty().WithMessage("Phone number is required.");
}
