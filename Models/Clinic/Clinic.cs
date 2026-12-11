
namespace Clinic.Models.Clinic;

public class Clinic
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? TimeZoneId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<ClinicMember> Members { get; set; }
        = new List<ClinicMember>();

    public ICollection<ClinicRole> Roles { get; set; }
        = new List<ClinicRole>();

    public ICollection<Patient> Patients { get; set; }
        = new List<Patient>();
}
