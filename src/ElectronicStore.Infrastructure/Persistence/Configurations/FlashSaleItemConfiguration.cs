using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class FlashSaleItemConfiguration : IEntityTypeConfiguration<FlashSaleItem>
{
    public void Configure(EntityTypeBuilder<FlashSaleItem> builder)
    {
        builder.HasKey(e => e.ItemId);

        builder.ToTable("FlashSaleItem");

        // Items of a deleted flash sale stay in the table so a restore brings them back.
        builder.HasQueryFilter(item => !item.FlashSale.IsDeleted);

        builder.Property(e => e.ItemId).HasColumnName("ItemID");
        builder.Property(e => e.FlashSaleId).HasColumnName("FlashSaleID");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");
        builder.Property(e => e.SellPrice).HasColumnType("decimal(18, 0)");
        builder.Property(e => e.RowVersion).IsRowVersion();

        builder.HasOne(d => d.FlashSale).WithMany(p => p.FlashSaleItems)
            .HasForeignKey(d => d.FlashSaleId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_FlashSaleItem_FlashSale");

        builder.HasOne(d => d.Product).WithMany(p => p.FlashSaleItems)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_FlashSaleItem_Product");
    }
}
