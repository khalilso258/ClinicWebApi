using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Clinic.Models.Clinic;

public class ClinicMemberConfiguration
    : IEntityTypeConfiguration<ClinicMember>
{
    public void Configure(EntityTypeBuilder<ClinicMember> builder)
    {
        builder.ToTable("ClinicMembers");

        builder.HasKey(x => x.Id);

        // Required for composite foreign keys.
        builder.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.Id
        });

        builder.Property(x => x.Status)
            .HasConversion<byte>();

        builder.Property(x => x.Status)
            .HasDefaultValue(ClinicMemberStatus.Active);

        builder.Property(x => x.JoinedAtUtc)
            .HasColumnType("datetime2");

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime2");

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnType("datetime2");

        // A user can have only one membership per clinic.
        builder.HasIndex(x => new
        {
            x.ClinicId,
            x.UserId
        })
        .IsUnique();

        builder.HasIndex(x => x.UserId);

        builder.HasOne(x => x.Clinic)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.ClinicMemberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
