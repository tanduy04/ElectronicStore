using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class AccountLoginProviderConfiguration : IEntityTypeConfiguration<AccountLoginProvider>
{
    public void Configure(EntityTypeBuilder<AccountLoginProvider> builder)
    {
        builder.HasKey(e => e.ProviderId).HasName("PK__AccountL__B54C689D8AAB858A");

        builder.ToTable("AccountLoginProvider");

        builder.HasIndex(e => new { e.AccountId, e.Provider }, "UQ_Provider_Account").IsUnique();

        builder.HasIndex(e => new { e.Provider, e.ProviderKey }, "UQ_Provider_Key").IsUnique();

        builder.Property(e => e.ProviderId).HasColumnName("ProviderID");
        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.Provider).HasMaxLength(50);
        builder.Property(e => e.ProviderEmail).HasMaxLength(256);
        builder.Property(e => e.ProviderKey).HasMaxLength(200);

        builder.HasOne(d => d.Account).WithMany(p => p.AccountLoginProviders)
            .HasForeignKey(d => d.AccountId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Provider_Account");
    }
}
