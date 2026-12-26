using System.ComponentModel.DataAnnotations;
using Clinic.Models.Clinic;
using Clinic.Models.Physiotherapy;
using Microsoft.AspNetCore.Http;

namespace Clinic.Contracts.Patients;

public sealed class CreatePatientRequest : IValidatableObject
{
    [Required]
    public PatientPersonalInformationRequest PersonalInformation { get; set; } = new();
    public PatientAddressRequest? Address { get; set; }
    public EmergencyContactRequest? EmergencyContact { get; set; }
    public List<CreatePatientMedicalConditionRequest>? MedicalConditions { get; set; }
    public List<CreatePatientSurgeryRequest>? Surgeries { get; set; }
    public List<CreatePatientFamilyHistoryRequest>? FamilyHistory { get; set; }
    public List<CreatePatientMedicationRequest>? Medications { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (
            var (items, name) in new (IEnumerable<object?>?, string)[]
            {
                (MedicalConditions, nameof(MedicalConditions)),
                (Surgeries, nameof(Surgeries)),
                (FamilyHistory, nameof(FamilyHistory)),
                (Medications, nameof(Medications)),
            }
        )
        {
            if (items?.Any(item => item is null) == true)
                yield return new ValidationResult($"{name} cannot contain null items.", [name]);
        }
    }
}

public sealed class CreatePatientMedicalConditionRequest
{
    [Required, StringLength(200)]
    public string ConditionName { get; set; } = string.Empty;
    public DateOnly? DiagnosedAt { get; set; }

    [Required, EnumDataType(typeof(MedicalRecordStatus))]
    public MedicalRecordStatus? Status { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}

public sealed class CreatePatientSurgeryRequest
{
    [Required, StringLength(200)]
    public string SurgeryName { get; set; } = string.Empty;
    public DateOnly? SurgeryDate { get; set; }

    [StringLength(200)]
    public string? Hospital { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}

public enum PatientFamilyRelationship : byte
{
    Father = 1,
    Mother = 2,
    Brother = 3,
    Sister = 4,
    Grandparent = 5,
    Other = 6,
}

public sealed class CreatePatientFamilyHistoryRequest : IValidatableObject
{
    [Required, EnumDataType(typeof(PatientFamilyRelationship))]
    public PatientFamilyRelationship? Relationship { get; set; }

    [Required, StringLength(200)]
    public string ConditionName { get; set; } = string.Empty;
    public bool IsCancer { get; set; }

    [StringLength(200)]
    public string? CancerType { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsCancer && string.IsNullOrWhiteSpace(CancerType))
            yield return new ValidationResult(
                "CancerType is required when IsCancer is true.",
                [nameof(CancerType)]
            );
    }
}

public sealed class CreatePatientMedicationRequest : IValidatableObject
{
    [Required, StringLength(200)]
    public string MedicationName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Purpose { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Dosage { get; set; }

    [StringLength(100)]
    public string? Frequency { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    [Required, EnumDataType(typeof(MedicalRecordStatus))]
    public MedicalRecordStatus? Status { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
            yield return new ValidationResult(
                "EndDate must be on or after StartDate.",
                [nameof(EndDate)]
            );
    }
}

public sealed class UploadPatientDocumentRequest
{
    [Required]
    public IFormFile? File { get; set; }

    [Required, EnumDataType(typeof(PatientDocumentType))]
    public PatientDocumentType DocumentType { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}

public sealed class PatientPersonalInformationRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }

    [EnumDataType(typeof(PatientGender))]
    public PatientGender? Gender { get; set; }

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }

    [EmailAddress, StringLength(256)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? NationalId { get; set; }

    [EnumDataType(typeof(BloodType))]
    public BloodType? BloodType { get; set; }

    [StringLength(4000)]
    public string? Notes { get; set; }
}

public sealed class PatientAddressRequest
{
    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(200)]
    public string? Street { get; set; }

    [StringLength(500)]
    public string? Details { get; set; }
}

public sealed class EmergencyContactRequest
{
    [StringLength(200)]
    public string? Name { get; set; }

    [StringLength(100)]
    public string? Relationship { get; set; }

    [Phone, StringLength(30)]
    public string? PhoneNumber { get; set; }

    [Phone, StringLength(30)]
    public string? AlternatePhoneNumber { get; set; }
}
