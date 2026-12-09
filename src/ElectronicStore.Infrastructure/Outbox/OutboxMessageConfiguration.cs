using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Outbox;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Type).HasMaxLength(256);
        builder.Property(m => m.Error).HasMaxLength(OutboxMessage.MaxErrorLength);

        // The processor only ever reads the messages still waiting, oldest first.
        builder.HasIndex(m => m.OccurredOnUtc).HasFilter("[ProcessedOnUtc] IS NULL");
    }
}
