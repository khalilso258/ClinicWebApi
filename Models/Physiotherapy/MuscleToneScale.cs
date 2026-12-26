using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class MuscleToneScale
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public ICollection<MuscleToneScaleGrade> Grades { get; set; } =
        new List<MuscleToneScaleGrade>();
}
