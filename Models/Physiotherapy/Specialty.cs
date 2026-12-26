using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class Specialty
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public ICollection<ClinicSpecialty> ClinicSpecialties { get; set; } =
        new List<ClinicSpecialty>();
}
