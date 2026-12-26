using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapySession
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid EpisodeId { get; set; }
    public Guid? TreatmentPlanId { get; set; }
    public int SessionNumber { get; set; }
    public DateTime AppointmentAtUtc { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public SessionStatus Status { get; set; }
    public string? AssessmentNotes { get; set; }
    public byte? ImprovementRating { get; set; }
    public byte? PainBefore { get; set; }
    public byte? PainAfter { get; set; }
    public string? PreTreatmentEvaluation { get; set; }
    public string? PostTreatmentEvaluation { get; set; }
    public string? TreatmentSummary { get; set; }
    public string? Recommendations { get; set; }
    public string? GeneralNotes { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public PhysiotherapyEpisode Episode { get; set; } = null!;
    public PhysiotherapyTreatmentPlan? TreatmentPlan { get; set; }
    public ICollection<PhysiotherapyAssessment> Assessments { get; set; } =
        new List<PhysiotherapyAssessment>();
    public ICollection<PhysiotherapySessionTreatment> Treatments { get; set; } =
        new List<PhysiotherapySessionTreatment>();
    public ICollection<HomeExercisePrescription> ExercisePrescriptions { get; set; } =
        new List<HomeExercisePrescription>();
}
