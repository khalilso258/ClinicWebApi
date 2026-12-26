using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapyAssessment
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid EpisodeId { get; set; }
    public Guid? SessionId { get; set; }
    public AssessmentType AssessmentType { get; set; }
    public DateTime AssessmentDateUtc { get; set; }
    public byte? PainLevel { get; set; }
    public string Notes { get; set; } = null!;
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public PhysiotherapyEpisode Episode { get; set; } = null!;
    public PhysiotherapySession? Session { get; set; }
    public ICollection<MuscleStrengthMeasurement> StrengthMeasurements { get; set; } =
        new List<MuscleStrengthMeasurement>();
    public ICollection<MuscleToneMeasurement> ToneMeasurements { get; set; } =
        new List<MuscleToneMeasurement>();
}
