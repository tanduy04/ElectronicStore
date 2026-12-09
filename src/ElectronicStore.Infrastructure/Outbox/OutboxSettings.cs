using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Outbox;

public sealed class OutboxSettings
{
    public const string SectionName = "Outbox";

    /// <summary>Whether the background service polls; tests turn it off and process on demand.</summary>
    public bool Enabled { get; init; } = true;

    [Range(1, 3600)]
    public int IntervalSeconds { get; init; } = 10;

    [Range(1, 1000)]
    public int BatchSize { get; init; } = 20;

    /// <summary>A message that failed this many times is left for someone to look at.</summary>
    [Range(1, 100)]
    public int MaxAttempts { get; init; } = 5;
}
