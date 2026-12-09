namespace ElectronicStore.Application.Abstractions.Caching;

/// <summary>
/// A query whose result is cached by <c>CachingBehavior</c>. Only queries that read shared catalogue data
/// belong here: never stock checks, carts, orders, prices at checkout or anything about the caller.
/// </summary>
public interface ICacheableQuery
{
    /// <summary>Unique for every distinct result, so it includes each parameter of the query.</summary>
    string CacheKey { get; }

    /// <summary>What the result is made of; commands drop it through these tags when that data changes.</summary>
    IReadOnlyCollection<string> CacheTags { get; }

    TimeSpan CacheDuration { get; }

    /// <summary>False for requests too rare to be worth an entry, such as deep pages of a list.</summary>
    bool IsCacheable => true;

    /// <summary>Staff see more than customers (cost prices), so each group gets its own entry.</summary>
    bool VariesByStaff => false;
}
