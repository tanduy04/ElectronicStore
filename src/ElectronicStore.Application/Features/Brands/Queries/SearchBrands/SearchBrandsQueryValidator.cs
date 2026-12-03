using FluentValidation;

namespace ElectronicStore.Application.Features.Brands.Queries.SearchBrands;

internal sealed class SearchBrandsQueryValidator : AbstractValidator<SearchBrandsQuery>
{
    public SearchBrandsQueryValidator() =>
        RuleFor(q => q.Name).NotEmpty().WithMessage("Search term is required.");
}
