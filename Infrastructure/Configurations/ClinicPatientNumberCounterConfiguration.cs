using Clinic.Models.Clinic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public sealed class ClinicPatientNumberCounterConfiguration : IEntityTypeConfiguration<ClinicPatientNumberCounter>
{
    public void Configure(EntityTypeBuilder<ClinicPatientNumberCounter> builder)
    {
        builder.ToTable("ClinicPatientNumberCounters");
        builder.HasKey(counter => counter.ClinicId);
        builder.Property(counter => counter.NextNumber).IsRequired();
        builder.HasOne<global::Clinic.Models.Clinic.Clinic>().WithMany().HasForeignKey(counter => counter.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
