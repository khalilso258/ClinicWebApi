using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PatientMedication
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid PatientId { get; set; }
    public string MedicationName { get; set; } = null!;
    public string Purpose { get; set; } = null!;
    public string? Dosage { get; set; }
    public string? Frequency { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public MedicalRecordStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Patient Patient { get; set; } = null!;
}
