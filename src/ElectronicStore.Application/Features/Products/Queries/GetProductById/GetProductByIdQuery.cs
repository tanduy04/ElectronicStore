using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(int ProductId) : IRequest<Result<ProductResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => $"products:{ProductId}";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.Products];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Products;

    bool ICacheableQuery.VariesByStaff => true;
}
