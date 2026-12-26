using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PatientSurgery
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid PatientId { get; set; }
    public string SurgeryName { get; set; } = null!;
    public DateOnly? SurgeryDate { get; set; }
    public string? Hospital { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Patient Patient { get; set; } = null!;
}
