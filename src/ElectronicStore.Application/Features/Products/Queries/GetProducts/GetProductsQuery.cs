using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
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
    int PageSize) : IRequest<PagedList<ProductResponse>>, IPagedQuery, ICacheableQuery
{
    /// <summary>Shoppers rarely go past the first pages; deeper ones are read fresh instead of filling the cache.</summary>
    private const int MaxCachedPage = 5;

    string ICacheableQuery.CacheKey =>
        $"products:list:{CategoryId}:{BrandId}:{SupplierId}:{ProductSorting.Normalize(SortBy, SortOrder)}:{Page}:{PageSize}";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Products];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Products;

    bool ICacheableQuery.IsCacheable => Page <= MaxCachedPage;

    bool ICacheableQuery.VariesByStaff => true;
}
