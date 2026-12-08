using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Clinic.Models.Clinic;

public class ClinicRolePermissionConfiguration
    : IEntityTypeConfiguration<ClinicRolePermission>
{
    public void Configure(EntityTypeBuilder<ClinicRolePermission> builder)
    {
        builder.ToTable("ClinicRolePermissions");

        builder.HasKey(x => new
        {
            x.ClinicId,
            x.RoleId,
            x.PermissionId
        });

        builder.Property(x => x.GrantedAtUtc)
            .HasColumnType("datetime2");

        // The role must belong to this clinic.
        builder.HasOne(x => x.ClinicRole)
            .WithMany(x => x.Permissions)
            .HasForeignKey(x => new
            {
                x.ClinicId,
                x.RoleId
            })
            .HasPrincipalKey(x => new
            {
                x.ClinicId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Permissions are global, not clinic-specific.
        builder.HasOne(x => x.Permission)
            .WithMany()
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}