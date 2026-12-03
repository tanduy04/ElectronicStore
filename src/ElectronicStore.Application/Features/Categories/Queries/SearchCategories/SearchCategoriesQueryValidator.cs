using FluentValidation;

namespace ElectronicStore.Application.Features.Categories.Queries.SearchCategories;

internal sealed class SearchCategoriesQueryValidator : AbstractValidator<SearchCategoriesQuery>
{
    public SearchCategoriesQueryValidator() =>
        RuleFor(q => q.Name).NotEmpty().WithMessage("Search term is required.");
}
