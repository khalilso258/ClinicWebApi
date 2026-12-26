namespace Clinic.Contracts.Patients;

public sealed record PatientListItemResponse(
    Guid Id,
    string MedicalRecordNumber,
    string FullName,
    string? PhoneNumber,
    string? Email,
    DateTime RegistrationDate,
    string Status
);

public sealed record PagedPatientsResponse(
    int TotalCount,
    int PageNumber,
    int PageSize,
    IReadOnlyList<PatientListItemResponse> Patients
);

public sealed record CreatedPatientResponse(
    Guid Id,
    string MedicalRecordNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    string? Gender,
    string? PhoneNumber,
    string? Email,
    string? NationalId,
    string? BloodType,
    string? Notes,
    CreatedPatientAddressResponse? Address,
    CreatedEmergencyContactResponse? EmergencyContact,
    DateTime RegistrationDate,
    bool IsActive
);

public sealed record CreatedPatientAddressResponse(
    string? Country,
    string? City,
    string? District,
    string? Street,
    string? Details
);

public sealed record CreatedEmergencyContactResponse(
    string? Name,
    string? Relationship,
    string? PhoneNumber,
    string? AlternatePhoneNumber
);

public sealed record PatientDetailsResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string MedicalRecordNumber,
    DateOnly? DateOfBirth,
    string? Gender,
    string? PhoneNumber,
    string? Email,
    string? NationalId,
    string? BloodType,
    string? Notes,
    bool IsActive,
    DateTime CreatedAtUtc,
    PatientDetailsAddressResponse? Address,
    IReadOnlyList<PatientMedicalConditionResponse> ChronicConditions,
    IReadOnlyList<PatientSurgeryResponse> Surgeries,
    IReadOnlyList<PatientFamilyHistoryResponse> FamilyMedicalHistory,
    IReadOnlyList<PatientMedicationResponse> Medications
);

public sealed record PatientMedicalConditionResponse(
    Guid Id,
    string ConditionName,
    DateOnly? DiagnosedAt,
    string Status,
    string? Notes
);

public sealed record PatientSurgeryResponse(
    Guid Id,
    string SurgeryName,
    DateOnly? SurgeryDate,
    string? Hospital,
    string? Notes
);

public sealed record PatientFamilyHistoryResponse(
    Guid Id,
    string Relationship,
    string ConditionName,
    bool IsCancer,
    string? CancerType,
    string? Notes
);

public sealed record PatientMedicationResponse(
    Guid Id,
    string MedicationName,
    string Purpose,
    string? Dosage,
    string? Frequency,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Status,
    string? Notes
);

public sealed record PatientDetailsAddressResponse(
    string? Country,
    string? City,
    string? District,
    string? Street,
    string? Details,
    PatientDetailsEmergencyContactResponse? EmergencyContact
);

public sealed record PatientDetailsEmergencyContactResponse(
    string? Name,
    string? Relationship,
    string? PhoneNumber,
    string? AlternatePhoneNumber
);

public sealed record PatientDocumentResponse(
    Guid Id,
    string FileName,
    string DocumentType,
    string? Description,
    string? Uploader,
    DateTime UploadedAtUtc,
    long FileSize
);
