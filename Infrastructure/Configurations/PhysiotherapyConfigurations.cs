using Clinic.Models.Physiotherapy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Configurations;

internal static class PhysConfig
{
    public static void Entity<T>(EntityTypeBuilder<T> b, string table)
        where T : class
    {
        b.ToTable(table);
        b.HasKey("Id");
    }

    public static void Tenant<T>(EntityTypeBuilder<T> b)
        where T : class => b.HasIndex("ClinicId");

    public static void Enum<T, TEnum>(PropertyBuilder<TEnum> p)
        where TEnum : struct, Enum => p.HasConversion<byte>();

    public static void Patient<T>(EntityTypeBuilder<T> b)
        where T : class =>
        b.HasOne<global::Clinic.Models.Clinic.Patient>("Patient")
            .WithMany()
            .HasForeignKey("ClinicId", "PatientId")
            .HasPrincipalKey("ClinicId", "Id")
            .OnDelete(DeleteBehavior.Restrict);

    public static void Episode<T>(EntityTypeBuilder<T> b)
        where T : class =>
        b.HasOne<PhysiotherapyEpisode>("Episode")
            .WithMany()
            .HasForeignKey("ClinicId", "EpisodeId")
            .HasPrincipalKey("ClinicId", "Id")
            .OnDelete(DeleteBehavior.Restrict);

    public static void Creator<T>(EntityTypeBuilder<T> b)
        where T : class =>
        b.HasOne<Clinic.Models.Clinic.ApplicationUser>()
            .WithMany()
            .HasForeignKey("CreatedByUserId")
            .OnDelete(DeleteBehavior.Restrict);
}

public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
{
    public void Configure(EntityTypeBuilder<Specialty> b)
    {
        PhysConfig.Entity(b, "Specialties");
        b.Property(x => x.Code).HasMaxLength(50).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.HasData(
            new Specialty
            {
                Id = Guid.Parse("a1000000-0000-0000-0000-000000000001"),
                Code = "PHYSIOTHERAPY",
                Name = "Physiotherapy",
                IsActive = true,
            }
        );
    }
}

public class ClinicSpecialtyConfiguration : IEntityTypeConfiguration<ClinicSpecialty>
{
    public void Configure(EntityTypeBuilder<ClinicSpecialty> b)
    {
        PhysConfig.Entity(b, "ClinicSpecialties");
        b.HasAlternateKey(x => new { x.ClinicId, x.Id });
        b.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.Id,
            x.IsEnabled,
        });
        b.HasIndex(x => new { x.ClinicId, x.SpecialtyId }).IsUnique();
        b.Property(x => x.ActivatedAtUtc).HasColumnType("datetime2");
        b.HasOne(x => x.Clinic)
            .WithMany()
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Specialty)
            .WithMany(x => x.ClinicSpecialties)
            .HasForeignKey(x => x.SpecialtyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PatientMedicalConditionConfiguration
    : IEntityTypeConfiguration<PatientMedicalCondition>
{
    public void Configure(EntityTypeBuilder<PatientMedicalCondition> b)
    {
        PhysConfig.Entity(b, "PatientMedicalConditions");
        PhysConfig.Tenant(b);
        PhysConfig.Patient(b);
        b.Property(x => x.ConditionName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
    }
}

public class PatientSurgeryConfiguration : IEntityTypeConfiguration<PatientSurgery>
{
    public void Configure(EntityTypeBuilder<PatientSurgery> b)
    {
        PhysConfig.Entity(b, "PatientSurgeries");
        PhysConfig.Tenant(b);
        PhysConfig.Patient(b);
        b.Property(x => x.SurgeryName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Hospital).HasMaxLength(200);
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
    }
}

public class PatientFamilyHistoryConfiguration : IEntityTypeConfiguration<PatientFamilyHistory>
{
    public void Configure(EntityTypeBuilder<PatientFamilyHistory> b)
    {
        PhysConfig.Entity(b, "PatientFamilyHistories");
        PhysConfig.Tenant(b);
        PhysConfig.Patient(b);
        b.Property(x => x.Relationship).HasMaxLength(100).IsRequired();
        b.Property(x => x.ConditionName).HasMaxLength(200).IsRequired();
        b.Property(x => x.CancerType).HasMaxLength(200);
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
    }
}

public class PatientMedicationConfiguration : IEntityTypeConfiguration<PatientMedication>
{
    public void Configure(EntityTypeBuilder<PatientMedication> b)
    {
        PhysConfig.Entity(b, "PatientMedications");
        PhysConfig.Tenant(b);
        PhysConfig.Patient(b);
        b.Property(x => x.MedicationName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Purpose).HasMaxLength(500).IsRequired();
        b.Property(x => x.Dosage).HasMaxLength(100);
        b.Property(x => x.Frequency).HasMaxLength(100);
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
    }
}

public class BodyRegionConfiguration : IEntityTypeConfiguration<BodyRegion>
{
    public void Configure(EntityTypeBuilder<BodyRegion> b)
    {
        PhysConfig.Entity(b, "BodyRegions");
        b.Property(x => x.Code).HasMaxLength(50).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.NameAr).HasMaxLength(150);
        b.HasIndex(x => x.Code).IsUnique();
        b.HasData(
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000001"),
                Code = "HEAD_NECK",
                Name = "Head and Neck",
                IsActive = true,
            },
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000002"),
                Code = "SHOULDER",
                Name = "Shoulder",
                IsActive = true,
            },
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000003"),
                Code = "UPPER_LIMB",
                Name = "Upper Limb",
                IsActive = true,
            },
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000004"),
                Code = "SPINE",
                Name = "Spine",
                IsActive = true,
            },
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000005"),
                Code = "HIP_PELVIS",
                Name = "Hip and Pelvis",
                IsActive = true,
            },
            new BodyRegion
            {
                Id = Guid.Parse("a2000000-0000-0000-0000-000000000006"),
                Code = "LOWER_LIMB",
                Name = "Lower Limb",
                IsActive = true,
            }
        );
    }
}

public class MuscleConfiguration : IEntityTypeConfiguration<Muscle>
{
    public void Configure(EntityTypeBuilder<Muscle> b)
    {
        PhysConfig.Entity(b, "Muscles");
        b.Property(x => x.Code).HasMaxLength(60).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.NameAr).HasMaxLength(150);
        b.HasIndex(x => x.Code).IsUnique();
        b.HasOne(x => x.BodyRegion)
            .WithMany(x => x.Muscles)
            .HasForeignKey(x => x.BodyRegionId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasData(
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000001"),
                Code = "TRAPEZIUS",
                Name = "Trapezius",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000002"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000002"),
                Code = "DELTOID",
                Name = "Deltoid",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000002"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000003"),
                Code = "BICEPS_BRACHII",
                Name = "Biceps brachii",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000003"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000004"),
                Code = "TRICEPS_BRACHII",
                Name = "Triceps brachii",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000003"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000005"),
                Code = "PECTORALIS_MAJOR",
                Name = "Pectoralis major",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000002"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000006"),
                Code = "LATISSIMUS_DORSI",
                Name = "Latissimus dorsi",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000004"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000007"),
                Code = "RECTUS_FEMORIS",
                Name = "Rectus femoris",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000006"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000008"),
                Code = "BICEPS_FEMORIS",
                Name = "Biceps femoris",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000006"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000009"),
                Code = "GASTROCNEMIUS",
                Name = "Gastrocnemius",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000006"),
                IsActive = true,
            },
            new Muscle
            {
                Id = Guid.Parse("a2100000-0000-0000-0000-000000000010"),
                Code = "GLUTEUS_MAXIMUS",
                Name = "Gluteus maximus",
                BodyRegionId = Guid.Parse("a2000000-0000-0000-0000-000000000005"),
                IsActive = true,
            }
        );
    }
}

public class PhysiotherapyEpisodeConfiguration : IEntityTypeConfiguration<PhysiotherapyEpisode>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyEpisode> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyEpisodes");
        b.HasAlternateKey(x => new { x.ClinicId, x.Id });
        b.HasIndex(x => new { x.ClinicId, x.PatientId });
        b.Property(x => x.MainComplaint).HasMaxLength(250).IsRequired();
        b.Property(x => x.ComplaintDescription).HasMaxLength(4000).IsRequired();
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(4000);
        b.Property(x => x.StartDateUtc).HasColumnType("datetime2");
        b.Property(x => x.EndDateUtc).HasColumnType("datetime2");
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
        PhysConfig.Patient(b);
        b.Property(x => x.ClinicSpecialtyEnabled).HasDefaultValue(true);
        b.HasOne(x => x.ClinicSpecialty)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.ClinicId,
                x.ClinicSpecialtyId,
                x.ClinicSpecialtyEnabled,
            })
            .HasPrincipalKey(x => new
            {
                x.ClinicId,
                x.Id,
                x.IsEnabled,
            })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.AffectedBodyRegion)
            .WithMany()
            .HasForeignKey(x => x.AffectedBodyRegionId)
            .OnDelete(DeleteBehavior.Restrict);
        PhysConfig.Creator(b);
    }
}

public class PhysiotherapyEpisodePrecautionConfiguration
    : IEntityTypeConfiguration<PhysiotherapyEpisodePrecaution>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyEpisodePrecaution> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyEpisodePrecautions");
        PhysConfig.Tenant(b);
        PhysConfig.Episode(b);
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        b.Property(x => x.Severity).HasConversion<byte>();
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
    }
}

public class PhysiotherapyAssessmentConfiguration
    : IEntityTypeConfiguration<PhysiotherapyAssessment>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyAssessment> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyAssessments");
        b.HasAlternateKey(x => new { x.ClinicId, x.Id });
        b.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.EpisodeId,
            x.Id,
        });
        b.HasIndex(x => new { x.ClinicId, x.EpisodeId });
        b.Property(x => x.AssessmentType).HasConversion<byte>();
        b.Property(x => x.PainLevel);
        b.Property(x => x.Notes).HasMaxLength(6000).IsRequired();
        b.Property(x => x.AssessmentDateUtc).HasColumnType("datetime2");
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
        b.ToTable(t =>
            t.HasCheckConstraint(
                "CK_PhysiotherapyAssessments_PainLevel",
                "[PainLevel] IS NULL OR [PainLevel] BETWEEN 0 AND 10"
            )
        );
        PhysConfig.Episode(b);
        b.HasOne(x => x.Session)
            .WithMany(x => x.Assessments)
            .HasForeignKey(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.SessionId,
            })
            .HasPrincipalKey(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.Id,
            })
            .OnDelete(DeleteBehavior.Restrict);
        PhysConfig.Creator(b);
    }
}

public class MuscleStrengthMeasurementConfiguration
    : IEntityTypeConfiguration<MuscleStrengthMeasurement>
{
    public void Configure(EntityTypeBuilder<MuscleStrengthMeasurement> b)
    {
        PhysConfig.Entity(b, "MuscleStrengthMeasurements");
        PhysConfig.Tenant(b);
        b.HasIndex(x => new
            {
                x.AssessmentId,
                x.MuscleId,
                x.Side,
            })
            .IsUnique();
        b.Property(x => x.Side).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.ToTable(t =>
            t.HasCheckConstraint(
                "CK_MuscleStrengthMeasurements_Grade",
                "[StrengthGrade] BETWEEN 0 AND 5"
            )
        );
        b.HasOne(x => x.Assessment)
            .WithMany(x => x.StrengthMeasurements)
            .HasForeignKey(x => new { x.ClinicId, x.AssessmentId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Muscle)
            .WithMany()
            .HasForeignKey(x => x.MuscleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MuscleToneScaleConfiguration : IEntityTypeConfiguration<MuscleToneScale>
{
    public void Configure(EntityTypeBuilder<MuscleToneScale> b)
    {
        PhysConfig.Entity(b, "MuscleToneScales");
        b.Property(x => x.Code).HasMaxLength(50).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
    }
}

public class MuscleToneScaleGradeConfiguration : IEntityTypeConfiguration<MuscleToneScaleGrade>
{
    public void Configure(EntityTypeBuilder<MuscleToneScaleGrade> b)
    {
        PhysConfig.Entity(b, "MuscleToneScaleGrades");
        b.Property(x => x.Code).HasMaxLength(50).IsRequired();
        b.Property(x => x.DisplayName).HasMaxLength(150).IsRequired();
        b.Property(x => x.NumericValue).HasPrecision(8, 2);
        b.HasIndex(x => new { x.ScaleId, x.Code }).IsUnique();
        b.HasIndex(x => new { x.ScaleId, x.SortOrder }).IsUnique();
        b.HasOne(x => x.Scale)
            .WithMany(x => x.Grades)
            .HasForeignKey(x => x.ScaleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MuscleToneMeasurementConfiguration : IEntityTypeConfiguration<MuscleToneMeasurement>
{
    public void Configure(EntityTypeBuilder<MuscleToneMeasurement> b)
    {
        PhysConfig.Entity(b, "MuscleToneMeasurements");
        PhysConfig.Tenant(b);
        b.HasIndex(x => new
            {
                x.AssessmentId,
                x.MuscleId,
                x.Side,
            })
            .IsUnique();
        b.Property(x => x.Side).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.Assessment)
            .WithMany(x => x.ToneMeasurements)
            .HasForeignKey(x => new { x.ClinicId, x.AssessmentId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Muscle)
            .WithMany()
            .HasForeignKey(x => x.MuscleId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ToneGrade)
            .WithMany()
            .HasForeignKey(x => x.ToneGradeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PhysiotherapyTreatmentPlanConfiguration
    : IEntityTypeConfiguration<PhysiotherapyTreatmentPlan>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyTreatmentPlan> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyTreatmentPlans");
        b.HasAlternateKey(x => new { x.ClinicId, x.Id });
        b.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.EpisodeId,
            x.Id,
        });
        b.HasIndex(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.VersionNumber,
            })
            .IsUnique();
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.TreatmentStrategy).HasMaxLength(5000).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(4000);
        b.ToTable(t =>
            t.HasCheckConstraint("CK_PhysiotherapyTreatmentPlans_Version", "[VersionNumber] > 0")
        );
        PhysConfig.Episode(b);
        PhysConfig.Creator(b);
    }
}

public class PhysiotherapyTreatmentPlanGoalConfiguration
    : IEntityTypeConfiguration<PhysiotherapyTreatmentPlanGoal>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyTreatmentPlanGoal> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyTreatmentPlanGoals");
        PhysConfig.Tenant(b);
        b.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.HasOne(x => x.TreatmentPlan)
            .WithMany(x => x.Goals)
            .HasForeignKey(x => new { x.ClinicId, x.TreatmentPlanId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PhysiotherapySessionConfiguration : IEntityTypeConfiguration<PhysiotherapySession>
{
    public void Configure(EntityTypeBuilder<PhysiotherapySession> b)
    {
        PhysConfig.Entity(b, "PhysiotherapySessions");
        b.HasAlternateKey(x => new { x.ClinicId, x.Id });
        b.HasAlternateKey(x => new
        {
            x.ClinicId,
            x.EpisodeId,
            x.Id,
        });
        b.HasIndex(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.SessionNumber,
            })
            .IsUnique();
        b.Property(x => x.Status).HasConversion<byte>();
        foreach (
            var p in new[]
            {
                nameof(PhysiotherapySession.AssessmentNotes),
                nameof(PhysiotherapySession.PreTreatmentEvaluation),
                nameof(PhysiotherapySession.PostTreatmentEvaluation),
                nameof(PhysiotherapySession.TreatmentSummary),
                nameof(PhysiotherapySession.Recommendations),
                nameof(PhysiotherapySession.GeneralNotes),
            }
        )
            b.Property(p).HasMaxLength(4000);
        foreach (
            var p in new[]
            {
                nameof(PhysiotherapySession.AppointmentAtUtc),
                nameof(PhysiotherapySession.StartedAtUtc),
                nameof(PhysiotherapySession.CompletedAtUtc),
                nameof(PhysiotherapySession.CreatedAtUtc),
            }
        )
            b.Property(p).HasColumnType("datetime2");
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PhysiotherapySessions_Number", "[SessionNumber] > 0");
            t.HasCheckConstraint(
                "CK_PhysiotherapySessions_Improvement",
                "[ImprovementRating] IS NULL OR [ImprovementRating] BETWEEN 1 AND 5"
            );
            t.HasCheckConstraint(
                "CK_PhysiotherapySessions_PainBefore",
                "[PainBefore] IS NULL OR [PainBefore] BETWEEN 0 AND 10"
            );
            t.HasCheckConstraint(
                "CK_PhysiotherapySessions_PainAfter",
                "[PainAfter] IS NULL OR [PainAfter] BETWEEN 0 AND 10"
            );
        });
        PhysConfig.Episode(b);
        b.HasOne(x => x.TreatmentPlan)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.TreatmentPlanId,
            })
            .HasPrincipalKey(x => new
            {
                x.ClinicId,
                x.EpisodeId,
                x.Id,
            })
            .OnDelete(DeleteBehavior.Restrict);
        PhysConfig.Creator(b);
    }
}

public class PhysiotherapyTreatmentMethodConfiguration
    : IEntityTypeConfiguration<PhysiotherapyTreatmentMethod>
{
    public void Configure(EntityTypeBuilder<PhysiotherapyTreatmentMethod> b)
    {
        PhysConfig.Entity(b, "PhysiotherapyTreatmentMethods");
        b.Property(x => x.Code).HasMaxLength(60).IsRequired();
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.Description).HasMaxLength(1000);
        b.HasIndex(x => x.Code).IsUnique();
        b.HasData(
            new PhysiotherapyTreatmentMethod
            {
                Id = Guid.Parse("a3000000-0000-0000-0000-000000000001"),
                Code = "MANUAL_THERAPY",
                Name = "Manual Therapy",
                IsActive = true,
            },
            new PhysiotherapyTreatmentMethod
            {
                Id = Guid.Parse("a3000000-0000-0000-0000-000000000002"),
                Code = "THERAPEUTIC_EXERCISES",
                Name = "Therapeutic Exercises",
                IsActive = true,
            },
            new PhysiotherapyTreatmentMethod
            {
                Id = Guid.Parse("a3000000-0000-0000-0000-000000000003"),
                Code = "ELECTRICAL_STIMULATION",
                Name = "Electrical Stimulation",
                IsActive = true,
            },
            new PhysiotherapyTreatmentMethod
            {
                Id = Guid.Parse("a3000000-0000-0000-0000-000000000004"),
                Code = "ULTRASOUND_THERAPY",
                Name = "Ultrasound Therapy",
                IsActive = true,
            },
            new PhysiotherapyTreatmentMethod
            {
                Id = Guid.Parse("a3000000-0000-0000-0000-000000000005"),
                Code = "HEAT_THERAPY",
                Name = "Heat Therapy",
                IsActive = true,
            }
        );
    }
}

public class PhysiotherapySessionTreatmentConfiguration
    : IEntityTypeConfiguration<PhysiotherapySessionTreatment>
{
    public void Configure(EntityTypeBuilder<PhysiotherapySessionTreatment> b)
    {
        PhysConfig.Entity(b, "PhysiotherapySessionTreatments");
        PhysConfig.Tenant(b);
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.Parameters).HasMaxLength(2000);
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.ToTable(t =>
            t.HasCheckConstraint(
                "CK_PhysiotherapySessionTreatments_Duration",
                "[DurationMinutes] IS NULL OR [DurationMinutes] > 0"
            )
        );
        b.HasOne(x => x.Session)
            .WithMany(x => x.Treatments)
            .HasForeignKey(x => new { x.ClinicId, x.SessionId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TreatmentMethod)
            .WithMany()
            .HasForeignKey(x => x.TreatmentMethodId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> b)
    {
        PhysConfig.Entity(b, "Exercises");
        b.HasAlternateKey(x => new { x.OwnerScopeId, x.Id });
        b.Property(x => x.OwnerScopeId).HasDefaultValue(Guid.Empty);
        b.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Exercises_OwnerScope",
                "([OwnerClinicId] IS NULL AND [OwnerScopeId] = '00000000-0000-0000-0000-000000000000') OR ([OwnerClinicId] IS NOT NULL AND [OwnerScopeId] = [OwnerClinicId])"
            )
        );
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.NormalizedName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.Instructions).HasMaxLength(4000);
        b.Property(x => x.Equipment).HasMaxLength(500);
        b.Property(x => x.VideoUrl).HasMaxLength(2048);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
        b.HasIndex(x => new { x.OwnerClinicId, x.NormalizedName }).IsUnique();
        b.HasOne(x => x.OwnerClinic)
            .WithMany()
            .HasForeignKey(x => x.OwnerClinicId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BodyRegion)
            .WithMany()
            .HasForeignKey(x => x.BodyRegionId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TargetMuscle)
            .WithMany()
            .HasForeignKey(x => x.TargetMuscleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class HomeExercisePrescriptionConfiguration
    : IEntityTypeConfiguration<HomeExercisePrescription>
{
    public void Configure(EntityTypeBuilder<HomeExercisePrescription> b)
    {
        PhysConfig.Entity(b, "HomeExercisePrescriptions");
        PhysConfig.Tenant(b);
        b.Property(x => x.ExerciseNameSnapshot).HasMaxLength(200).IsRequired();
        b.Property(x => x.InstructionsSnapshot).HasMaxLength(4000).IsRequired();
        b.Property(x => x.Frequency).HasMaxLength(200);
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2");
        b.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_HomeExercisePrescriptions_ExerciseOwner",
                "[ExerciseOwnerScopeId] = '00000000-0000-0000-0000-000000000000' OR [ExerciseOwnerScopeId] = [ClinicId]"
            );
            t.HasCheckConstraint(
                "CK_HomeExercisePrescriptions_Nonnegative",
                "([Sets] IS NULL OR [Sets] > 0) AND ([Repetitions] IS NULL OR [Repetitions] > 0) AND ([HoldSeconds] IS NULL OR [HoldSeconds] > 0)"
            );
        });
        b.HasOne(x => x.TreatmentPlan)
            .WithMany(x => x.ExercisePrescriptions)
            .HasForeignKey(x => new { x.ClinicId, x.TreatmentPlanId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Exercise)
            .WithMany()
            .HasForeignKey(x => new { x.ExerciseOwnerScopeId, x.ExerciseId })
            .HasPrincipalKey(x => new { x.OwnerScopeId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PrescribedDuringSession)
            .WithMany(x => x.ExercisePrescriptions)
            .HasForeignKey(x => new { x.ClinicId, x.PrescribedDuringSessionId })
            .HasPrincipalKey(x => new { x.ClinicId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
