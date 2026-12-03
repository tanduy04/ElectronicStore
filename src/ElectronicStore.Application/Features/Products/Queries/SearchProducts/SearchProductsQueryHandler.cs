using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.SearchProducts;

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
