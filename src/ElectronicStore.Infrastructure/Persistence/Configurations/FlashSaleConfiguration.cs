using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class FlashSaleConfiguration : IEntityTypeConfiguration<FlashSale>
{
    public void Configure(EntityTypeBuilder<FlashSale> builder)
    {
        builder.ToTable("FlashSale");

        builder.Property(e => e.FlashSaleId).HasColumnName("FlashSaleID");
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.EndTime).HasPrecision(0);
        builder.Property(e => e.FlashSaleName).HasMaxLength(100);
        builder.Property(e => e.StartTime).HasPrecision(0);
    }
}
