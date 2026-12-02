using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasKey(e => new { e.CartId, e.ProductId });

        builder.Property(e => e.CartId).HasColumnName("CartID");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");

        builder.HasOne(d => d.CartNavigation).WithMany(p => p.Carts)
            .HasForeignKey(d => d.CartId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Carts_Account");

        builder.HasOne(d => d.Product).WithMany(p => p.Carts)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Carts_Product");
    }
}
