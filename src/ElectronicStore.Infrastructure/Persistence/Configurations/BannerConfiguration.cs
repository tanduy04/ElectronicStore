using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> builder)
    {
        builder.HasKey(e => e.BannerId).HasName("PK__Banners__32E86A31AC15F565");

        builder.Property(e => e.BannerId).HasColumnName("BannerID");
        builder.Property(e => e.BannerName).HasMaxLength(200);
        builder.Property(e => e.ImageUrl).HasMaxLength(500);
    }
}
