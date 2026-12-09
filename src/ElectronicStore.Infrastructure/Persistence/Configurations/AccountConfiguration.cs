using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(e => e.AccountId).HasName("PK__Accounts__349DA5862E333233");

        builder.HasIndex(e => e.Email, "IX_Accounts_Email");

        builder.HasIndex(e => e.Email, "UQ_Accounts_Email").IsUnique();

        builder.HasIndex(e => e.Username, "UQ_Accounts_Username").IsUnique();

        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.Avatar).HasMaxLength(256);
        builder.Property(e => e.Email).HasMaxLength(256);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.LoginType)
            .HasMaxLength(20)
            .HasDefaultValue("Local");
        builder.Property(e => e.PasswordHash).HasMaxLength(500);
        builder.Property(e => e.PasswordResetTokenHash).HasMaxLength(64);
        builder.HasIndex(e => e.PasswordResetTokenHash).HasFilter("[PasswordResetTokenHash] IS NOT NULL");
        builder.Property(e => e.RoleId)
            .HasDefaultValue(3)
            .HasColumnName("RoleID");
        builder.Property(e => e.Username).HasMaxLength(50);

        builder.HasOne(d => d.Role).WithMany(p => p.Accounts)
            .HasForeignKey(d => d.RoleId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Accounts_Roles");
    }
}
