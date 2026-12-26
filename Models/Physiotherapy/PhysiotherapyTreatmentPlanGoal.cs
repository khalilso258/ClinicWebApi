using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapyTreatmentPlanGoal
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid TreatmentPlanId { get; set; }
    public string Description { get; set; } = null!;
    public DateOnly? TargetDate { get; set; }
    public GoalStatus Status { get; set; }
    public string? Notes { get; set; }
    public PhysiotherapyTreatmentPlan TreatmentPlan { get; set; } = null!;
}
