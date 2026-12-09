using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Caching;

public sealed class CacheSettings
{
    public const string SectionName = "Cache";

    /// <summary>
    /// How long an instance keeps an entry in its own memory. With Redis and several instances, a change made
    /// through one instance reaches the memory of the others within this time.
    /// </summary>
    [Range(1, 3600)]
    public int LocalExpirationSeconds { get; init; } = 60;
}
