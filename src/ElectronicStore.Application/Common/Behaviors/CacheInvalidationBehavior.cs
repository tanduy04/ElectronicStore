using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Common.Behaviors;

/// <summary>Drops the cached data an <see cref="ICacheInvalidatingCommand"/> changed, once it has succeeded.</summary>
public sealed class CacheInvalidationBehavior<TRequest, TResponse>(ICacheService cache)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheInvalidatingCommand
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next();

        if (response is not Result { IsFailure: true })
            await cache.RemoveByTagsAsync(request.CacheTagsToInvalidate, cancellationToken);

        return response;
    }
}
