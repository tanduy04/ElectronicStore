namespace ElectronicStore.Application.Abstractions.Caching;

/// <summary>A command that changes cached data; once it succeeds, entries with these tags are dropped.</summary>
public interface ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> CacheTagsToInvalidate { get; }
}
