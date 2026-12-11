using Clinic.Models.Clinic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PatientDocumentConfiguration : IEntityTypeConfiguration<PatientDocument>
{
    public void Configure(EntityTypeBuilder<PatientDocument> builder)
    {
        builder.ToTable("PatientDocuments");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentType).HasConversion<byte>();
        builder.Property(x => x.FileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.FileUrl).HasMaxLength(2048).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.UploadedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(x => new { x.ClinicId, x.PatientId, x.UploadedAtUtc });

        builder.HasOne(x => x.Patient)
            .WithMany(x => x.Documents)
            .HasForeignKey(x => new { x.ClinicId, x.PatientId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
