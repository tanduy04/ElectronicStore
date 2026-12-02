using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class FavoriteProductConfiguration : IEntityTypeConfiguration<FavoriteProduct>
{
    public void Configure(EntityTypeBuilder<FavoriteProduct> builder)
    {
        builder.HasKey(e => e.FavoriteId).HasName("PK__Favorite__CE74FAF569CE0FC7");

        builder.HasIndex(e => new { e.AccountId, e.ProductId }, "UQ_Favorite_Account_Product").IsUnique();

        builder.Property(e => e.FavoriteId).HasColumnName("FavoriteID");
        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");

        builder.HasOne(d => d.Account).WithMany(p => p.FavoriteProducts)
            .HasForeignKey(d => d.AccountId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Favorite_Account");

        builder.HasOne(d => d.Product).WithMany(p => p.FavoriteProducts)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Favorite_Product");
    }
}
