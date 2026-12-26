using Clinic.Models.Clinic;

namespace Clinic.Models.Physiotherapy;

public class PhysiotherapyEpisode
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public Guid PatientId { get; set; }
    public Guid ClinicSpecialtyId { get; set; }
    public bool ClinicSpecialtyEnabled { get; set; } = true;
    public string MainComplaint { get; set; } = null!;
    public string ComplaintDescription { get; set; } = null!;
    public Guid? AffectedBodyRegionId { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime? EndDateUtc { get; set; }
    public EpisodeStatus Status { get; set; }
    public string? Notes { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Patient Patient { get; set; } = null!;
    public ClinicSpecialty ClinicSpecialty { get; set; } = null!;
    public BodyRegion? AffectedBodyRegion { get; set; }
}
