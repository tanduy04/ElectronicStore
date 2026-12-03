using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.GetProducts;

/// <summary>Products of a category, brand or supplier (any combination), inactive ones included.</summary>
public sealed record GetProductsQuery(
    int? CategoryId,
    int? BrandId,
    int? SupplierId,
    string? SortBy,
    string? SortOrder,
    int Page,
    int PageSize) : IRequest<PageResponse<ProductResponse>>, IPagedQuery;
