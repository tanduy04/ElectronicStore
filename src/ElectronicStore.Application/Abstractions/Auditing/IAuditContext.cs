namespace ElectronicStore.Application.Abstractions.Auditing;

/// <summary>Who made the current change and from where, recorded with every audit entry.</summary>
public interface IAuditContext
{
    /// <summary>The caller's account; null for anonymous callers and background work.</summary>
    int? UserId { get; }

    string? IpAddress { get; }

    /// <summary>The same id the API returns in error responses, so a failure can be matched to its changes.</summary>
    string? TraceId { get; }
}
