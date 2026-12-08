using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Clinic.Models.Clinic;

public class ClinicRoleConfiguration
    : IEntityTypeConfiguration<ClinicRole>
{
    public void Configure(EntityTypeBuilder<ClinicRole> builder)
    {
        builder.ToTable("ClinicRoles");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.Id
        });

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.NormalizedName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.IsSystemRole)
            .HasDefaultValue(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2");

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnType("datetime2");

        // Role names must be unique within the same clinic.
        builder.HasIndex(x => new
        {
            x.ClinicId,
            x.NormalizedName
        })
        .IsUnique();

        builder.HasOne(x => x.Clinic)
            .WithMany(x => x.Roles)
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
