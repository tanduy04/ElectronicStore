using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A58C70E37DE");

        builder.Property(e => e.PaymentId).HasColumnName("PaymentID");
        builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.CustomerId).HasColumnName("CustomerID");
        builder.Property(e => e.Method)
            .HasMaxLength(100)
            .HasConversion<string>();
        builder.Property(e => e.OrderCode).HasMaxLength(50);
        builder.Property(e => e.Status)
            .HasMaxLength(50)
            .HasConversion<string>();
        builder.Property(e => e.TransactionCode).HasMaxLength(200);

        builder.HasOne(d => d.Customer).WithMany(p => p.Payments)
            .HasForeignKey(d => d.CustomerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Payments_Customer");

        builder.HasOne(d => d.OrderCodeNavigation).WithMany(p => p.Payments)
            .HasForeignKey(d => d.OrderCode)
            .HasConstraintName("FK_Payments_Orders");
    }
}
