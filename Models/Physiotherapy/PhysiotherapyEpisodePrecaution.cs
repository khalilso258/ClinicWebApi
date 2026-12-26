using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapyEpisodePrecaution
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid EpisodeId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public PrecautionSeverity Severity { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public PhysiotherapyEpisode Episode { get; set; } = null!;
}
