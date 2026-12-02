using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3AC3CAF328");

        builder.Property(e => e.RoleId).HasColumnName("RoleID");
        builder.Property(e => e.Description).HasMaxLength(255);
        builder.Property(e => e.RoleName).HasMaxLength(50);

        // Accounts.RoleID defaults to 3, so the ids are part of the schema contract.
        builder.HasData(
            new Role { RoleId = 1, RoleName = RoleNames.Admin },
            new Role { RoleId = 2, RoleName = RoleNames.Employee },
            new Role { RoleId = 3, RoleName = RoleNames.Customer });
    }
}
