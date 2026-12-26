using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class HomeExercisePrescription
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid TreatmentPlanId { get; set; }
    public Guid ExerciseId { get; set; }
    public Guid ExerciseOwnerScopeId { get; set; }
    public Guid? PrescribedDuringSessionId { get; set; }
    public string ExerciseNameSnapshot { get; set; } = null!;
    public string InstructionsSnapshot { get; set; } = null!;
    public int? Sets { get; set; }
    public int? Repetitions { get; set; }
    public int? HoldSeconds { get; set; }
    public string? Frequency { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public PrescriptionStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public PhysiotherapyTreatmentPlan TreatmentPlan { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
    public PhysiotherapySession? PrescribedDuringSession { get; set; }
}
