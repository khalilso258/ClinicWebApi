using System.ComponentModel.DataAnnotations;
using Clinic.Models.Clinic;
using Microsoft.AspNetCore.Http;

namespace Clinic.Contracts.Patients;

public sealed class CreatePatientRequest
{
    [Required]
    public PatientPersonalInformationRequest PersonalInformation { get; set; } = new();
    public PatientAddressRequest? Address { get; set; }
    public EmergencyContactRequest? EmergencyContact { get; set; }
}

public sealed class UploadPatientDocumentRequest
{
    [Required] public IFormFile? File { get; set; }
    [Required, EnumDataType(typeof(PatientDocumentType))]
    public PatientDocumentType DocumentType { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
}

public sealed class PatientPersonalInformationRequest
{
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    [EnumDataType(typeof(PatientGender))] public PatientGender? Gender { get; set; }
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    [EmailAddress, StringLength(256)] public string? Email { get; set; }
    [StringLength(100)] public string? NationalId { get; set; }
    [EnumDataType(typeof(BloodType))] public BloodType? BloodType { get; set; }
    [StringLength(4000)] public string? Notes { get; set; }
}

public sealed class PatientAddressRequest
{
    [StringLength(100)] public string? Country { get; set; }
    [StringLength(100)] public string? City { get; set; }
    [StringLength(100)] public string? District { get; set; }
    [StringLength(200)] public string? Street { get; set; }
    [StringLength(500)] public string? Details { get; set; }
}

public sealed class EmergencyContactRequest
{
    [StringLength(200)] public string? Name { get; set; }
    [StringLength(100)] public string? Relationship { get; set; }
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    [Phone, StringLength(30)] public string? AlternatePhoneNumber { get; set; }
}
