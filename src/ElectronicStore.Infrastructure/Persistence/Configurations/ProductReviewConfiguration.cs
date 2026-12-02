using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.HasKey(e => e.ReviewId).HasName("PK__ProductR__74BC79AE15776CF2");

        builder.Property(e => e.ReviewId).HasColumnName("ReviewID");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.FullName).HasMaxLength(100);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.ParentId).HasColumnName("ParentID");
        builder.Property(e => e.Phone)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.ProductId).HasColumnName("ProductID");

        builder.HasOne(d => d.Product).WithMany(p => p.ProductReviews)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Reviews_Products");
    }
}
