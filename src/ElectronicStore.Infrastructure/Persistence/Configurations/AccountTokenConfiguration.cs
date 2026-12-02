using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class AccountTokenConfiguration : IEntityTypeConfiguration<AccountToken>
{
    public void Configure(EntityTypeBuilder<AccountToken> builder)
    {
        builder.HasKey(e => e.TokenId).HasName("PK__AccountT__658FEE8AF37F8F96");

        builder.HasIndex(e => e.RefreshToken, "UQ_Token_RefreshToken").IsUnique();

        builder.Property(e => e.TokenId).HasColumnName("TokenID");
        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.DeviceInfo).HasMaxLength(500);
        builder.Property(e => e.RefreshToken).HasMaxLength(500);

        builder.HasOne(d => d.Account).WithMany(p => p.AccountTokens)
            .HasForeignKey(d => d.AccountId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Tokens_Account");
    }
}
