using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class Muscle
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? NameAr { get; set; }
    public Guid BodyRegionId { get; set; }
    public bool IsActive { get; set; } = true;
    public BodyRegion BodyRegion { get; set; } = null!;
}
