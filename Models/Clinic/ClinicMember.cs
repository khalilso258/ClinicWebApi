
namespace Clinic.Models.Clinic;

public enum ClinicMemberStatus : byte
{
    Active = 1,
    Suspended = 2,
    Removed = 3
}

public class ClinicMember
{
    public Guid Id { get; set; }

    public Guid ClinicId { get; set; }

    public Guid UserId { get; set; }

    public ClinicMemberStatus Status { get; set; }

    public DateTime JoinedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public Clinic Clinic { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;

    public ICollection<ClinicMemberRole> RoleAssignments { get; set; }
        = new List<ClinicMemberRole>();
}