using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapySessionTreatment
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid SessionId { get; set; }
    public Guid TreatmentMethodId { get; set; }
    public string? Description { get; set; }
    public int? DurationMinutes { get; set; }
    public string? Parameters { get; set; }
    public string? Notes { get; set; }
    public PhysiotherapySession Session { get; set; } = null!;
    public PhysiotherapyTreatmentMethod TreatmentMethod { get; set; } = null!;
}
