namespace Clinic.Models.Clinic;
public class ClinicRole
{
    public Guid Id { get; set; }

    public Guid ClinicId { get; set; }

    public string Name { get; set; } = null!;

    public string NormalizedName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public Clinic Clinic { get; set; } = null!;

    public ICollection<ClinicMemberRole> MemberAssignments { get; set; }
        = new List<ClinicMemberRole>();

    public ICollection<ClinicRolePermission> Permissions { get; set; }
        = new List<ClinicRolePermission>();
}