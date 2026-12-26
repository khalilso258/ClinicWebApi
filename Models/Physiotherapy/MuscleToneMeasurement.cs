using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class MuscleToneMeasurement
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid AssessmentId { get; set; }
    public Guid MuscleId { get; set; }
    public BodySide Side { get; set; }
    public Guid ToneGradeId { get; set; }
    public string? Notes { get; set; }
    public PhysiotherapyAssessment Assessment { get; set; } = null!;
    public Muscle Muscle { get; set; } = null!;
    public MuscleToneScaleGrade ToneGrade { get; set; } = null!;
}
