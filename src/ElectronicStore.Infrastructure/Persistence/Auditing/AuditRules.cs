using System.Collections.Concurrent;
using ElectronicStore.Domain.Common;

namespace ElectronicStore.Infrastructure.Persistence.Auditing;

/// <summary>What the audit log records for one entity type, read once per type.</summary>
internal sealed class AuditRules
{
    /// <summary>Already on the row itself and implied by the log entry's action, user and time.</summary>
    private static readonly string[] BookkeepingProperties =
    [
        nameof(IAuditable.CreatedAt), nameof(IAuditable.CreatedBy),
        nameof(IAuditable.UpdatedAt), nameof(IAuditable.UpdatedBy),
        nameof(ISoftDeletable.IsDeleted), nameof(ISoftDeletable.DeletedAt), nameof(ISoftDeletable.DeletedBy),
    ];

    private static readonly ConcurrentDictionary<Type, AuditRules> Cache = new();

    private readonly HashSet<string> _skippedProperties;

    private AuditRules(Type entityType)
    {
        IsAudited = !entityType.IsDefined(typeof(AuditIgnoreAttribute), inherit: true);
        _skippedProperties = entityType.GetProperties()
            .Where(p => p.IsDefined(typeof(AuditIgnoreAttribute), inherit: true))
            .Select(p => p.Name)
            .Concat(BookkeepingProperties)
            .ToHashSet();
    }

    public bool IsAudited { get; }

    public static AuditRules For(Type entityType) => Cache.GetOrAdd(entityType, type => new AuditRules(type));

    public bool Records(string propertyName) => !_skippedProperties.Contains(propertyName);
}
