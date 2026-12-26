using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PatientMedicalCondition
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid PatientId { get; set; }
    public string ConditionName { get; set; } = null!;
    public DateOnly? DiagnosedAt { get; set; }
    public MedicalRecordStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Patient Patient { get; set; } = null!;
}
