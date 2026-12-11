using Clinic.Models.Clinic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.ClinicId, x.Id });

        builder.Property(x => x.MedicalRecordNumber).HasMaxLength(50).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Gender).HasConversion<byte?>();
        builder.Property(x => x.PhoneNumber).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.NationalId).HasMaxLength(100);
        builder.Property(x => x.ProfileImageUrl).HasMaxLength(2048);
        builder.Property(x => x.BloodType).HasConversion<byte?>();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
        builder.Property(x => x.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(x => new { x.ClinicId, x.MedicalRecordNumber }).IsUnique();
        builder.HasIndex(x => new { x.ClinicId, x.FirstName, x.LastName });
        builder.HasIndex(x => new { x.ClinicId, x.PhoneNumber });

        builder.HasOne(x => x.Clinic)
            .WithMany(x => x.Patients)
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
