using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.HasKey(e => e.ImageId).HasName("PK__ProductI__7516F4EC80AEB1BD");

        builder.Property(e => e.ImageId).HasColumnName("ImageID");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");
        builder.Property(e => e.UrlProductImage).HasMaxLength(500);

        builder.HasOne(d => d.Product).WithMany(p => p.ProductImages)
            .HasForeignKey(d => d.ProductId)
            // Images are part of the product: removing one from the product deletes it.
            .OnDelete(DeleteBehavior.ClientCascade)
            .HasConstraintName("FK_ProductImages_Products");
    }
}
