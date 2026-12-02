using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ElectronicStore.Infrastructure.Persistence.Auditing;

/// <summary>
/// A change captured before saving. Old values only exist before the save, while the key of a
/// new row only exists after it, so the log entry is completed once the save has succeeded.
/// </summary>
internal sealed class PendingAuditEntry
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly EntityEntry _entry;
    private readonly AuditRules _rules;
    private readonly AuditLog _log;

    private PendingAuditEntry(EntityEntry entry, AuditRules rules, AuditLog log)
    {
        _entry = entry;
        _rules = rules;
        _log = log;
    }

    /// <summary>Returns null when the entity is not audited or nothing it records has changed.</summary>
    public static PendingAuditEntry? Capture(EntityEntry entry, AuditHeader header)
    {
        var rules = AuditRules.For(entry.Metadata.ClrType);
        if (!rules.IsAudited)
            return null;

        var log = new AuditLog
        {
            UserId = header.UserId,
            TimestampUtc = header.TimestampUtc,
            IpAddress = header.IpAddress,
            TraceId = header.TraceId,
            Action = ActionOf(entry),
            EntityName = entry.Metadata.ClrType.Name
        };

        switch (log.Action)
        {
            case AuditAction.Create:
                break; // Key and values are read after the save, when generated ones are known.

            case AuditAction.Delete:
                log.EntityId = KeyOf(entry);
                log.OldValues = Serialize(Recorded(entry, rules).ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));
                break;

            default:
                var changed = Recorded(entry, rules).Where(HasChanged).ToList();
                if (changed.Count == 0 && log.Action == AuditAction.Update)
                    return null;

                log.EntityId = KeyOf(entry);
                if (changed.Count != 0)
                {
                    log.OldValues = Serialize(changed.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));
                    log.NewValues = Serialize(changed.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
                    log.ChangedColumns = Serialize(changed.Select(p => p.Metadata.Name));
                }
                break;
        }

        return new PendingAuditEntry(entry, rules, log);
    }

    /// <summary>Called after a successful save; only new rows still need their key and values.</summary>
    public AuditLog Complete()
    {
        if (_log.Action == AuditAction.Create)
        {
            _log.EntityId = KeyOf(_entry);
            _log.NewValues = Serialize(Recorded(_entry, _rules).ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
        }

        return _log;
    }

    private static string KeyOf(EntityEntry entry) => string.Join(",", entry.Properties
        .Where(p => p.Metadata.IsPrimaryKey())
        .Select(p => Convert.ToString(p.CurrentValue, CultureInfo.InvariantCulture)));

    private static AuditAction ActionOf(EntityEntry entry)
    {
        if (entry.State == EntityState.Added)
            return AuditAction.Create;

        if (entry.State == EntityState.Deleted)
            return AuditAction.Delete;

        if (entry.Entity is ISoftDeletable softDeletable)
        {
            var isDeleted = entry.Property(nameof(ISoftDeletable.IsDeleted));
            if (HasChanged(isDeleted))
                return softDeletable.IsDeleted ? AuditAction.SoftDelete : AuditAction.Restore;
        }

        return AuditAction.Update;
    }

    private static IEnumerable<PropertyEntry> Recorded(EntityEntry entry, AuditRules rules) =>
        entry.Properties.Where(p => rules.Records(p.Metadata.Name));

    /// <remarks><c>Update()</c> marks every column modified, so compare the values too.</remarks>
    private static bool HasChanged(PropertyEntry property) =>
        property.IsModified && !Equals(property.OriginalValue, property.CurrentValue);

    private static string Serialize<T>(T value) => JsonSerializer.Serialize(value, JsonOptions);
}
