using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6ED3D569FC7");

        builder.HasIndex(e => e.ProductName, "IX_Products_ProductName");

        builder.Property(e => e.ProductId).HasColumnName("ProductID");
        builder.Property(e => e.BrandId).HasColumnName("BrandID");
        builder.Property(e => e.CategoryId).HasColumnName("CategoryID");
        builder.Property(e => e.CostPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.OriginalPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.ProductName).HasMaxLength(300);
        builder.Property(e => e.SellPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.SupplierId).HasColumnName("SupplierID");

        builder.HasOne(d => d.Brand).WithMany(p => p.Products)
            .HasForeignKey(d => d.BrandId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Products_Brands");

        builder.HasOne(d => d.Category).WithMany(p => p.Products)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Products_Categories");

        builder.HasOne(d => d.Supplier).WithMany(p => p.Products)
            .HasForeignKey(d => d.SupplierId)
            .HasConstraintName("FK_Products_Supplier");
    }
}
