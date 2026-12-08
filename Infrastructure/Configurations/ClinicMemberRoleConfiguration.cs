using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Clinic.Models.Clinic;
public class ClinicMemberRoleConfiguration
    : IEntityTypeConfiguration<ClinicMemberRole>
{
    public void Configure(EntityTypeBuilder<ClinicMemberRole> builder)
    {
        builder.ToTable("ClinicMemberRoles");

        builder.HasKey(x => new
        {
            x.ClinicId,
            x.ClinicMemberId,
            x.RoleId
        });

        builder.Property(x => x.AssignedAtUtc)
            .HasColumnType("datetime2");

        // Ensure membership belongs to this clinic.
        builder.HasOne(x => x.ClinicMember)
            .WithMany(x => x.RoleAssignments)
            .HasForeignKey(x => new
            {
                x.ClinicId,
                x.ClinicMemberId
            })
            .HasPrincipalKey(x => new
            {
                x.ClinicId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Ensure role belongs to the same clinic.
        builder.HasOne(x => x.ClinicRole)
            .WithMany(x => x.MemberAssignments)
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
    }
}