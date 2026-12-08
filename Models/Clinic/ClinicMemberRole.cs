namespace Clinic.Models.Clinic;

public class ClinicMemberRole
{
    public Guid ClinicId { get; set; }

    public Guid ClinicMemberId { get; set; }

    public Guid RoleId { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public ClinicMember ClinicMember { get; set; } = null!;

    public ClinicRole ClinicRole { get; set; } = null!;
}