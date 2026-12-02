using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.HasKey(e => e.BrandId).HasName("PK__Brands__DAD4F3BEEDB61A64");

        builder.Property(e => e.BrandId).HasColumnName("BrandID");
        builder.Property(e => e.BrandImage).HasMaxLength(200);
        builder.Property(e => e.BrandName).HasMaxLength(200);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
    }
}
