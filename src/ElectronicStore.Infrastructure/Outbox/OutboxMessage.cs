using ElectronicStore.Domain.Common;

namespace ElectronicStore.Infrastructure.Outbox;

/// <summary>
/// A domain event saved in the same transaction as the change that raised it, handled later by
/// <see cref="OutboxProcessor"/> and retried until it succeeds or runs out of attempts.
/// </summary>
[AuditIgnore]
public sealed class OutboxMessage
{
    public const int MaxErrorLength = 2000;

    private OutboxMessage()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Full name of the event type.</summary>
    public string Type { get; private set; } = null!;

    /// <summary>The event as JSON.</summary>
    public string Content { get; private set; } = null!;

    public DateTime OccurredOnUtc { get; private set; }

    public DateTime? ProcessedOnUtc { get; private set; }

    public int Attempts { get; private set; }

    /// <summary>Why the last attempt failed.</summary>
    public string? Error { get; private set; }

    public static OutboxMessage Create(string type, string content, DateTime occurredOnUtc) => new()
    {
        Id = Guid.NewGuid(),
        Type = type,
        Content = content,
        OccurredOnUtc = occurredOnUtc
    };

    public void MarkProcessed(DateTime processedOnUtc)
    {
        ProcessedOnUtc = processedOnUtc;
        Error = null;
    }

    public void MarkFailed(string error)
    {
        Attempts++;
        Error = error.Length <= MaxErrorLength ? error : error[..MaxErrorLength];
    }}
