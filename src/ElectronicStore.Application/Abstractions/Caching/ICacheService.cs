namespace ElectronicStore.Application.Abstractions.Caching;

/// <summary>Stores read results so repeated reads skip the database.</summary>
public interface ICacheService
{
    /// <summary>
    /// Returns the cached value for <paramref name="key"/>, or runs <paramref name="factory"/> once (even for
    /// many callers at the same time) and caches what it returns.
    /// </summary>
    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        IReadOnlyCollection<string> tags,
        TimeSpan duration,
        CancellationToken cancellationToken);

    /// <summary>Drops every entry carrying one of <paramref name="tags"/>.</summary>
    Task RemoveByTagsAsync(IReadOnlyCollection<string> tags, CancellationToken cancellationToken);
}
