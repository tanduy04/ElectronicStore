using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Queries.GetCategories;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => "categories:list";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Categories];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Catalog;
}
