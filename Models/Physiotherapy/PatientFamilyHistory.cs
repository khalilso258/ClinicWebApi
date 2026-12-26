using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PatientFamilyHistory
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid PatientId { get; set; }
    public string Relationship { get; set; } = null!;
    public string ConditionName { get; set; } = null!;
    public bool IsCancer { get; set; }
    public string? CancerType { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Patient Patient { get; set; } = null!;
}
