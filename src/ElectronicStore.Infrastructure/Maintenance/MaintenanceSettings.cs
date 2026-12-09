using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Maintenance;

public sealed class MaintenanceSettings
{
    public const string SectionName = "Maintenance";

    /// <summary>Whether the background service runs; tests turn it off and run the job on demand.</summary>
    public bool Enabled { get; init; } = true;

    [Range(1, 168)]
    public int IntervalHours { get; init; } = 24;

    /// <summary>How long a soft deleted record keeps its images, so it can be restored whole.</summary>
    [Range(1, 3650)]
    public int DeletedImageRetentionDays { get; init; } = 90;

    [Range(1, 3650)]
    public int AuditLogRetentionDays { get; init; } = 365;

    [Range(1, 365)]
    public int ProcessedOutboxRetentionDays { get; init; } = 7;
}
