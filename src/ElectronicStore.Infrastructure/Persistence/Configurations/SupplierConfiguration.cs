using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Supplier");

        builder.Property(e => e.SupplierId).HasColumnName("SupplierID");
        builder.Property(e => e.SupplierAddress).HasMaxLength(100);
        builder.Property(e => e.SupplierName).HasMaxLength(255);
        builder.Property(e => e.SupplierPhone).HasMaxLength(10);
    }
}
