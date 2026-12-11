namespace Clinic.Models.Clinic;

public enum PatientGender : byte
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum BloodType : byte
{
    APositive = 1,
    ANegative = 2,
    BPositive = 3,
    BNegative = 4,
    ABPositive = 5,
    ABNegative = 6,
    OPositive = 7,
    ONegative = 8
}

public enum PatientDocumentType : byte
{
    MedicalRecord = 1,
    LabResult = 2,
    Imaging = 3,
    Prescription = 4,
    Insurance = 5,
    Identification = 6,
    Other = 7
}

public class Patient
{
    public Guid Id { get; set; }
    public Guid ClinicId { get; set; }
    public string MedicalRecordNumber { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateOnly? DateOfBirth { get; set; }
    public PatientGender? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? NationalId { get; set; }
    public string? ProfileImageUrl { get; set; }
    public BloodType? BloodType { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public Clinic Clinic { get; set; } = null!;
    public PatientAddress? Address { get; set; }
    public ICollection<PatientDocument> Documents { get; set; } = new List<PatientDocument>();
}
