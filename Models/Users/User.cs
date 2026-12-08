
using Microsoft.AspNetCore.Identity;
namespace Clinic.Models.Clinic;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? ProfileImageUrl { get; set; }

    public string? TimeZoneId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? LastLoginAtUtc { get; set; }

    public ICollection<ClinicMember> ClinicMemberships { get; set; }
        = new List<ClinicMember>();
}