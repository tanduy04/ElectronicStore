using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.HasKey(e => e.VoucherId).HasName("PK__Voucher__3AEE79C1352A66CA");

        builder.ToTable("Voucher");

        builder.HasIndex(e => e.VoucherCode, "UQ__Voucher__7F0ABCA9AD400CC0").IsUnique();

        builder.Property(e => e.VoucherId).HasColumnName("VoucherID");
        builder.Property(e => e.DiscountType)
            .HasMaxLength(50)
            // Existing rows hold "percent" and "amount"; EF never hands a null to the converter.
            .HasConversion(
                v => v!.Value.ToString().ToLowerInvariant(),
                v => Enum.Parse<DiscountType>(v, true));
        builder.Property(e => e.DiscountValue).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.EndDate).HasColumnType("datetime");
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.StartDate).HasColumnType("datetime");
        builder.Property(e => e.VoucherCode).HasMaxLength(50);
        builder.Property(e => e.VoucherName).HasMaxLength(200);
    }
}
