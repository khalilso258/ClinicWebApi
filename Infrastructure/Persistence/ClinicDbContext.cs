using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Clinic.Models.Clinic;
using Clinic.Models.Physiotherapy;
using ClinicEntity = global::Clinic.Models.Clinic.Clinic;

public class ClinicDbContext
    : IdentityUserContext<ApplicationUser, Guid>
{
    public ClinicDbContext(
        DbContextOptions<ClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClinicEntity> Clinics => Set<ClinicEntity>();

    public DbSet<ClinicMember> ClinicMembers => Set<ClinicMember>();

    public DbSet<ClinicRole> ClinicRoles => Set<ClinicRole>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<ClinicMemberRole> ClinicMemberRoles
        => Set<ClinicMemberRole>();

    public DbSet<ClinicPatientNumberCounter> ClinicPatientNumberCounters
        => Set<ClinicPatientNumberCounter>();

    public DbSet<ClinicRolePermission> ClinicRolePermissions
        => Set<ClinicRolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<ClinicSpecialty> ClinicSpecialties => Set<ClinicSpecialty>();
    public DbSet<PatientMedicalCondition> PatientMedicalConditions => Set<PatientMedicalCondition>();
    public DbSet<PatientSurgery> PatientSurgeries => Set<PatientSurgery>();
    public DbSet<PatientFamilyHistory> PatientFamilyHistories => Set<PatientFamilyHistory>();
    public DbSet<PatientMedication> PatientMedications => Set<PatientMedication>();
    public DbSet<PhysiotherapyEpisode> PhysiotherapyEpisodes => Set<PhysiotherapyEpisode>();
    public DbSet<PhysiotherapyEpisodePrecaution> PhysiotherapyEpisodePrecautions => Set<PhysiotherapyEpisodePrecaution>();
    public DbSet<BodyRegion> BodyRegions => Set<BodyRegion>();
    public DbSet<Muscle> Muscles => Set<Muscle>();
    public DbSet<PhysiotherapyAssessment> PhysiotherapyAssessments => Set<PhysiotherapyAssessment>();
    public DbSet<MuscleStrengthMeasurement> MuscleStrengthMeasurements => Set<MuscleStrengthMeasurement>();
    public DbSet<MuscleToneScale> MuscleToneScales => Set<MuscleToneScale>();
    public DbSet<MuscleToneScaleGrade> MuscleToneScaleGrades => Set<MuscleToneScaleGrade>();
    public DbSet<MuscleToneMeasurement> MuscleToneMeasurements => Set<MuscleToneMeasurement>();
    public DbSet<PhysiotherapyTreatmentPlan> PhysiotherapyTreatmentPlans => Set<PhysiotherapyTreatmentPlan>();
    public DbSet<PhysiotherapyTreatmentPlanGoal> PhysiotherapyTreatmentPlanGoals => Set<PhysiotherapyTreatmentPlanGoal>();
    public DbSet<PhysiotherapySession> PhysiotherapySessions => Set<PhysiotherapySession>();
    public DbSet<PhysiotherapyTreatmentMethod> PhysiotherapyTreatmentMethods => Set<PhysiotherapyTreatmentMethod>();
    public DbSet<PhysiotherapySessionTreatment> PhysiotherapySessionTreatments => Set<PhysiotherapySessionTreatment>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<HomeExercisePrescription> HomeExercisePrescriptions => Set<HomeExercisePrescription>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ClinicDbContext).Assembly);
    }
}
