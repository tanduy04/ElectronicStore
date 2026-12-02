using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(e => e.OrderCode).HasName("PK__Orders__C3905BAF199D1041");

        builder.HasIndex(e => e.OrderCode, "IX_Orders_OrderCode");

        builder.HasIndex(e => e.OrderCode, "UQ__Orders__999B5229D6034ED3").IsUnique();

        builder.Property(e => e.OrderCode).HasMaxLength(50);
        builder.Property(e => e.CustomerId).HasColumnName("CustomerID");
        builder.Property(e => e.DiscountPoint).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.DiscountVoucher).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
        builder.Property(e => e.FullName).HasMaxLength(255);
        builder.Property(e => e.Note).HasMaxLength(1000);
        builder.Property(e => e.OrderDate).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.PaymentMethod)
            .HasMaxLength(50)
            .HasConversion<string>();
        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.ShippingAddress).HasMaxLength(500);
        builder.Property(e => e.Status)
            .HasMaxLength(50)
            .HasConversion<string>()
            .HasDefaultValue(OrderStatus.Pending);
        builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.UsePoint).HasColumnName("usePoint");
        builder.Property(e => e.VoucherCode)
            .HasMaxLength(10)
            .IsUnicode(false)
            .IsFixedLength();

        builder.HasOne(d => d.Customer).WithMany(p => p.Orders)
            .HasForeignKey(d => d.CustomerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Orders_Customers");

        builder.HasOne(d => d.Employee).WithMany(p => p.Orders)
            .HasForeignKey(d => d.EmployeeId)
            .HasConstraintName("FK_Orders_Employees");
    }
}
