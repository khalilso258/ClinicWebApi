namespace Clinic.Models.Clinic;

public sealed class ClinicPatientNumberCounter
{
    public Guid ClinicId { get; set; }
    public long NextNumber { get; set; }
}
