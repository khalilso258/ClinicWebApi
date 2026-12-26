using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class ClinicSpecialty
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid SpecialtyId { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime ActivatedAtUtc { get; set; }
    public global::Clinic.Models.Clinic.Clinic Clinic { get; set; } = null!;
    public Specialty Specialty { get; set; } = null!;
}
