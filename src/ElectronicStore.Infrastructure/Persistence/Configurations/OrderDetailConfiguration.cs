using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.HasKey(e => e.OrderDetailId).HasName("PK__OrderDet__D3B9D30CEC1AE971");

        builder.Property(e => e.OrderDetailId).HasColumnName("OrderDetailID");
        builder.Property(e => e.OrderCode).HasMaxLength(50);
        builder.Property(e => e.OrderId).HasColumnName("OrderID");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");
        builder.Property(e => e.Quantity).HasDefaultValue(1);
        builder.Property(e => e.TotalPrice)
            .HasComputedColumnSql("([Quantity]*[UnitPrice])", true)
            .HasColumnType("decimal(29, 2)");
        builder.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

        builder.HasOne(d => d.OrderCodeNavigation).WithMany(p => p.OrderDetails)
            .HasForeignKey(d => d.OrderCode)
            .HasConstraintName("FK_OrderDetails_Orders");

        builder.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_OrderDetails_Products");
    }
}
