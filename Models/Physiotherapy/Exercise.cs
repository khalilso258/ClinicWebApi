using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class Exercise
{
    public static readonly Guid GlobalOwnerScopeId = Guid.Empty;
    public Guid Id { get; set; }
    public Guid? OwnerClinicId { get; set; }
    public Guid OwnerScopeId { get; set; }
    public string Name { get; set; } = null!;
    public string NormalizedName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public Guid? BodyRegionId { get; set; }
    public Guid? TargetMuscleId { get; set; }
    public string? Equipment { get; set; }
    public string? VideoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public global::Clinic.Models.Clinic.Clinic? OwnerClinic { get; set; }
    public BodyRegion? BodyRegion { get; set; }
    public Muscle? TargetMuscle { get; set; }
}
