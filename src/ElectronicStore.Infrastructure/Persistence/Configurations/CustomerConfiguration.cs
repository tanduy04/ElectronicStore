using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B89A4A7A3D");

        builder.Property(e => e.CustomerId).HasColumnName("CustomerID");
        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.Phone)
            .HasMaxLength(50)
            .IsUnicode(false);
        builder.Property(e => e.Point).HasColumnName("point");

        builder.HasOne(d => d.Account).WithMany(p => p.Customers)
            .HasForeignKey(d => d.AccountId)
            .HasConstraintName("FK_Customers_Account");
    }
}
