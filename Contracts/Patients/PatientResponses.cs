namespace Clinic.Contracts.Patients;

public sealed record PatientListItemResponse(Guid Id, string MedicalRecordNumber, string FullName,
    string? PhoneNumber, string? Email, DateTime RegistrationDate, string Status);

public sealed record PagedPatientsResponse(int TotalCount, int PageNumber, int PageSize,
    IReadOnlyList<PatientListItemResponse> Patients);

public sealed record CreatedPatientResponse(Guid Id, string MedicalRecordNumber, string FirstName,
    string LastName, DateOnly? DateOfBirth, string? Gender, string? PhoneNumber, string? Email,
    string? NationalId, string? BloodType, string? Notes, CreatedPatientAddressResponse? Address,
    CreatedEmergencyContactResponse? EmergencyContact, DateTime RegistrationDate, bool IsActive);

public sealed record CreatedPatientAddressResponse(string? Country, string? City, string? District,
    string? Street, string? Details);

public sealed record CreatedEmergencyContactResponse(string? Name, string? Relationship,
    string? PhoneNumber, string? AlternatePhoneNumber);

public sealed record PatientDetailsResponse(Guid Id, string FirstName, string LastName,
    string MedicalRecordNumber, DateOnly? DateOfBirth, string? Gender, string? PhoneNumber,
    string? Email, string? NationalId, string? BloodType, string? Notes, bool IsActive,
    DateTime CreatedAtUtc, PatientDetailsAddressResponse? Address);

public sealed record PatientDetailsAddressResponse(string? Country, string? City, string? District,
    string? Street, string? Details, PatientDetailsEmergencyContactResponse? EmergencyContact);

public sealed record PatientDetailsEmergencyContactResponse(string? Name, string? Relationship,
    string? PhoneNumber, string? AlternatePhoneNumber);

public sealed record PatientDocumentResponse(Guid Id, string FileName, string DocumentType,
    string? Description, string? Uploader, DateTime UploadedAtUtc, long FileSize);
