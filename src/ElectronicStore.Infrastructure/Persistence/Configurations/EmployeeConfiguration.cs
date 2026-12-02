using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF1738EDD12");

        builder.HasIndex(e => e.AccountId, "UQ__Employee__349DA587AC78E745").IsUnique();

        builder.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
        builder.Property(e => e.AccountId).HasColumnName("AccountID");
        builder.Property(e => e.Address).HasMaxLength(500);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.FullName).HasMaxLength(200);
        builder.Property(e => e.Phone)
            .HasMaxLength(10)
            .IsUnicode(false);
        builder.Property(e => e.Position).HasMaxLength(100);
        builder.Property(e => e.Salary).HasColumnType("decimal(18, 2)");

        builder.HasOne(d => d.Account).WithOne(p => p.Employee)
            .HasForeignKey<Employee>(d => d.AccountId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Employees_Account");
    }
}
