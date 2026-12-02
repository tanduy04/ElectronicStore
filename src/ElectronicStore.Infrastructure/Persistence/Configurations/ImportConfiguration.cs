using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class ImportConfiguration : IEntityTypeConfiguration<Import>
{
    public void Configure(EntityTypeBuilder<Import> builder)
    {
        builder.HasKey(e => e.ImportId).HasName("PK__Imports__8697678A003ABEFC");

        builder.HasIndex(e => e.ImportCode, "IX_Imports_ImportCode");

        builder.HasIndex(e => e.ImportCode, "UQ__Imports__43999138C02200B8").IsUnique();

        builder.Property(e => e.ImportId).HasColumnName("ImportID");
        builder.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
        builder.Property(e => e.ImportCode).HasMaxLength(50);
        builder.Property(e => e.ImportDate).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.Note).HasMaxLength(1000);
        builder.Property(e => e.PaymentStatus)
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasConversion<string>();
        builder.Property(e => e.Status)
            .HasMaxLength(50)
            .HasConversion<string>();
        builder.Property(e => e.SupplierId).HasColumnName("SupplierID");
        builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

        builder.HasOne(d => d.Employee).WithMany(p => p.Imports)
            .HasForeignKey(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Imports_Employees");

        builder.HasOne(d => d.Supplier).WithMany(p => p.Imports)
            .HasForeignKey(d => d.SupplierId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Import_Supplier");
    }
}
