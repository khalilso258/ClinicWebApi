using Clinic.Models.Clinic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PatientAddressConfiguration : IEntityTypeConfiguration<PatientAddress>
{
    public void Configure(EntityTypeBuilder<PatientAddress> builder)
    {
        builder.ToTable("PatientAddresses");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Country).HasMaxLength(100);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.District).HasMaxLength(100);
        builder.Property(x => x.Street).HasMaxLength(200);
        builder.Property(x => x.Details).HasMaxLength(500);
        builder.Property(x => x.EmergencyContactName).HasMaxLength(200);
        builder.Property(x => x.EmergencyContactRelationship).HasMaxLength(100);
        builder.Property(x => x.EmergencyContactPhone).HasMaxLength(30);
        builder.Property(x => x.EmergencyContactAlternatePhone).HasMaxLength(30);

        builder.HasIndex(x => new { x.ClinicId, x.PatientId }).IsUnique();

        builder.HasOne(x => x.Patient)
            .WithOne(x => x.Address)
            .HasForeignKey<PatientAddress>(x => new { x.ClinicId, x.PatientId })
            .HasPrincipalKey<Patient>(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
