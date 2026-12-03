using ElectronicStore.Application.Common.Pagination;
using FluentValidation;

namespace ElectronicStore.Application.Features.Products.Queries.SearchProducts;

internal sealed class SearchProductsQueryValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsQueryValidator()
    {
        RuleFor(q => q.Search).NotEmpty();
        Include(new PagedQueryValidator());
    }
}
