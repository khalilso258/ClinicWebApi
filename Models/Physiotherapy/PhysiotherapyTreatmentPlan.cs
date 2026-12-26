using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapyTreatmentPlan
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid EpisodeId { get; set; }
    public int VersionNumber { get; set; }
    public TreatmentPlanStatus Status { get; set; }
    public string TreatmentStrategy { get; set; } = null!;
    public int? FrequencyPerWeek { get; set; }
    public int? ExpectedSessions { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Notes { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public PhysiotherapyEpisode Episode { get; set; } = null!;
    public ICollection<PhysiotherapySession> Sessions { get; set; } =
        new List<PhysiotherapySession>();
    public ICollection<PhysiotherapyTreatmentPlanGoal> Goals { get; set; } =
        new List<PhysiotherapyTreatmentPlanGoal>();
    public ICollection<HomeExercisePrescription> ExercisePrescriptions { get; set; } =
        new List<HomeExercisePrescription>();
}
