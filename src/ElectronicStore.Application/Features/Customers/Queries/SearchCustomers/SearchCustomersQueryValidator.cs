using FluentValidation;

namespace ElectronicStore.Application.Features.Customers.Queries.SearchCustomers;

internal sealed class SearchCustomersQueryValidator : AbstractValidator<SearchCustomersQuery>
{
    public SearchCustomersQueryValidator() =>
        RuleFor(q => q.Phone).NotEmpty().WithMessage("Phone number is required.");
}
