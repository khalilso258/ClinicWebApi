namespace Clinic.Models.Clinic;
public class ClinicRolePermission
{
    public Guid ClinicId { get; set; }

    public Guid RoleId { get; set; }

    public Guid PermissionId { get; set; }

    public DateTime GrantedAtUtc { get; set; }

    public ClinicRole ClinicRole { get; set; } = null!;

    public Permission Permission { get; set; } = null!;
}