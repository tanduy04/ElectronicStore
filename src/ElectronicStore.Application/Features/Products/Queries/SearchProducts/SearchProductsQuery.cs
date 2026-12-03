using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.SearchProducts;

/// <summary>Products whose name contains <paramref name="Search"/>.</summary>
public sealed record SearchProductsQuery(string? Search, string? SortBy, string? SortOrder, int Page, int PageSize)
    : IRequest<PageResponse<ProductResponse>>, IPagedQuery;
