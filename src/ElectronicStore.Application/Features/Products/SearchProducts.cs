using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Products;

/// <summary>Products whose name contains <paramref name="Search"/>.</summary>
public sealed record SearchProductsQuery(string? Search, string? SortBy, string? SortOrder, int Page, int PageSize)
    : IRequest<PageResponse<ProductResponse>>, IPagedQuery;

internal sealed class SearchProductsQueryValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsQueryValidator()
    {
        RuleFor(q => q.Search).NotEmpty();
        Include(new PagedQueryValidator());
    }
}

internal sealed class SearchProductsQueryHandler(IAppDbContext db, ProductReader reader)
    : IRequestHandler<SearchProductsQuery, PageResponse<ProductResponse>>
{
    public Task<PageResponse<ProductResponse>> Handle(SearchProductsQuery request, CancellationToken cancellationToken) =>
        reader.GetPageAsync(
            db.Products.Where(p => p.ProductName.Contains(request.Search!)),
            request.SortBy,
            request.SortOrder,
            request,
            cancellationToken);
}
