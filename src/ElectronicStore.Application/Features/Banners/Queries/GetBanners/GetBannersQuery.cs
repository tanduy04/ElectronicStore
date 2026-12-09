using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using MediatR;

namespace ElectronicStore.Application.Features.Banners.Queries.GetBanners;

public sealed record GetBannersQuery : IRequest<IReadOnlyList<BannerResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => "banners:list";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Banners];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Catalog;
}
