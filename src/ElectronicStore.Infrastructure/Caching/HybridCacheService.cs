using ElectronicStore.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Caching;

/// <summary>
/// Memory of this instance first, then Redis when it is configured, then the database. Concurrent misses
/// for one key run the factory once.
/// </summary>
internal sealed class HybridCacheService(
    HybridCache cache, IOptions<CacheSettings> options, ILogger<HybridCacheService> logger) : ICacheService
{
    private readonly TimeSpan _localExpiration = TimeSpan.FromSeconds(options.Value.LocalExpirationSeconds);

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        IReadOnlyCollection<string> tags,
        TimeSpan duration,
        CancellationToken cancellationToken)
    {
        var entry = new HybridCacheEntryOptions
        {
            Expiration = duration,
            LocalCacheExpiration = duration < _localExpiration ? duration : _localExpiration
        };

        // HybridCache may run the factory away from the caller's execution context, where the current HTTP
        // request (and so who is asking) is not visible. Run it in the caller's context instead.
        var callerContext = ExecutionContext.Capture();

        return await cache.GetOrCreateAsync(
            key, token => new ValueTask<T>(RunInContext(callerContext, factory, token)), entry, tags, cancellationToken);
    }

    private static Task<T> RunInContext<T>(
        ExecutionContext? context, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken)
    {
        if (context is null)
            return factory(cancellationToken);

        Task<T> task = null!;
        ExecutionContext.Run(context, _ => task = factory(cancellationToken), null);
        return task;
    }

    /// <summary>
    /// Never fails the change that asked for it: that change is already saved. This instance forgets the entries
    /// first; if Redis cannot be told, other instances keep the old data until it expires.
    /// </summary>
    public async Task RemoveByTagsAsync(IReadOnlyCollection<string> tags, CancellationToken cancellationToken)
    {
        try
        {
            await cache.RemoveByTagAsync(tags, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not drop cached {Tags} from the shared cache", tags);
        }
    }
}
