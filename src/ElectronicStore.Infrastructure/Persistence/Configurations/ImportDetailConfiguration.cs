using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class ImportDetailConfiguration : IEntityTypeConfiguration<ImportDetail>
{
    public void Configure(EntityTypeBuilder<ImportDetail> builder)
    {
        builder.HasKey(e => e.ImportDetailId).HasName("PK__ImportDe__CDFBBA515B884B36");

        builder.Property(e => e.ImportDetailId).HasColumnName("ImportDetailID");
        builder.Property(e => e.CostPrice).HasColumnType("decimal(18, 2)");
        builder.Property(e => e.ImportId).HasColumnName("ImportID");
        builder.Property(e => e.ProductId).HasColumnName("ProductID");
        builder.Property(e => e.Quantity).HasDefaultValue(1);
        builder.Property(e => e.TotalPrice)
            .HasComputedColumnSql("([Quantity]*[CostPrice])", true)
            .HasColumnType("decimal(29, 2)");

        builder.HasOne(d => d.Import).WithMany(p => p.ImportDetails)
            .HasForeignKey(d => d.ImportId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ImportDetails_Imports");

        builder.HasOne(d => d.Product).WithMany(p => p.ImportDetails)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_ImportDetails_Products");
    }
}
