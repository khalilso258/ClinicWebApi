using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class BodyRegion
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? NameAr { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Muscle> Muscles { get; set; } = new List<Muscle>();
}
