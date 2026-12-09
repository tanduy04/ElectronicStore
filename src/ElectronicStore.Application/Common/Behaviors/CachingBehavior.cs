using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Common.Behaviors;

/// <summary>Answers <see cref="ICacheableQuery"/>s from the cache; only successful results are stored.</summary>
public sealed class CachingBehavior<TRequest, TResponse>(ICacheService cache, ICurrentUser user)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheableQuery
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!request.IsCacheable)
            return await next();

        try
        {
            return await cache.GetOrCreateAsync(
                KeyOf(request),
                _ => ComputeAsync(next),
                request.CacheTags,
                request.CacheDuration,
                cancellationToken);
        }
        catch (UncachedResponse uncached)
        {
            // A failure (say, not found) is answered fresh every time, so it cannot outlive its cause.
            return (TResponse)uncached.Response;
        }
    }

    private static async Task<TResponse> ComputeAsync(RequestHandlerDelegate<TResponse> next)
    {
        var response = await next();
        return response is Result { IsFailure: true } ? throw new UncachedResponse(response!) : response;
    }

    private string KeyOf(TRequest request) =>
        request.VariesByStaff ? $"{request.CacheKey}:{(user.IsStaff() ? "staff" : "public")}" : request.CacheKey;

    /// <summary>Carries a failed response out of the cache factory, which caches whatever it returns.</summary>
    private sealed class UncachedResponse(object response) : Exception
    {
        public object Response { get; } = response;
    }
}
