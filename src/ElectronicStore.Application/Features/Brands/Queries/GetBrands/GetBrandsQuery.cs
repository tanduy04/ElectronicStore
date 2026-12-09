using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Queries.GetBrands;

/// <summary>All brands, or only those with products in <paramref name="CategoryId"/>.</summary>
public sealed record GetBrandsQuery(int? CategoryId = null) : IRequest<IReadOnlyList<BrandResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => $"brands:list:{CategoryId}";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Brands];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Catalog;
}
