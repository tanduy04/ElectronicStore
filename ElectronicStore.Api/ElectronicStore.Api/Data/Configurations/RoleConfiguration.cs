using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Api.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3AC3CAF328");

        builder.Property(e => e.RoleId).HasColumnName("RoleID");
        builder.Property(e => e.Description).HasMaxLength(255);
        builder.Property(e => e.RoleName).HasMaxLength(50);
    }
}
