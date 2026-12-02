namespace ElectronicStore.Infrastructure.Persistence.Auditing;

/// <summary>What every log entry of one save shares: who, when and from where.</summary>
internal sealed record AuditHeader(int? UserId, DateTime TimestampUtc, string? IpAddress, string? TraceId);
