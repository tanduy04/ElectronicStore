using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(e => e.AuditLogId);

        builder.Property(e => e.Action).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.EntityName).HasMaxLength(100);
        builder.Property(e => e.EntityId).HasMaxLength(64);
        builder.Property(e => e.ChangedColumns).HasMaxLength(2000);
        builder.Property(e => e.IpAddress).HasMaxLength(45);
        builder.Property(e => e.TraceId).HasMaxLength(128);

        // History of one record, newest changes, changes by one user.
        builder.HasIndex(e => new { e.EntityName, e.EntityId });
        builder.HasIndex(e => e.TimestampUtc);
        builder.HasIndex(e => e.UserId);
    }
}
