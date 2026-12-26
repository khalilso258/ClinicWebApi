using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class MuscleToneScaleGrade
{
    public Guid Id { get; set; }
    public Guid ScaleId { get; set; }
    public string Code { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public decimal? NumericValue { get; set; }
    public int SortOrder { get; set; }
    public MuscleToneScale Scale { get; set; } = null!;
}
