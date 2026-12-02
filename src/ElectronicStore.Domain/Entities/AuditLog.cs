using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

/// <summary>One change to one record, written in the same transaction as the change.</summary>
[AuditIgnore]
public class AuditLog
{
    public long AuditLogId { get; set; }

    /// <summary>The account that made the change; null for anonymous callers and background work.</summary>
    public int? UserId { get; set; }

    public AuditAction Action { get; set; }

    public string EntityName { get; set; } = null!;

    public string EntityId { get; set; } = null!;

    /// <summary>JSON object of the values before the change (changed columns only for updates).</summary>
    public string? OldValues { get; set; }

    /// <summary>JSON object of the values after the change (changed columns only for updates).</summary>
    public string? NewValues { get; set; }

    /// <summary>JSON array of the changed column names.</summary>
    public string? ChangedColumns { get; set; }

    public DateTime TimestampUtc { get; set; }

    public string? IpAddress { get; set; }

    public string? TraceId { get; set; }
}
