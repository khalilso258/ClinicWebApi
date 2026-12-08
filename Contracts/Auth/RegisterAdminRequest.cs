using System.ComponentModel.DataAnnotations;

namespace Clinic.Contracts.Auth;

public sealed class RegisterAdminRequest
{
    [Required, StringLength(100)] public string FirstName { get; init; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; init; } = string.Empty;
    [Required, EmailAddress, StringLength(256)] public string Email { get; init; } = string.Empty;
    [Required, StringLength(128, MinimumLength = 8)] public string Password { get; init; } = string.Empty;
    [Required, Phone] public string PhoneNumber { get; init; } = string.Empty;
    [Required, StringLength(200)] public string ClinicName { get; init; } = string.Empty;
    [Required, StringLength(500)] public string ClinicAddress { get; init; } = string.Empty;
    [Required, Phone] public string ClinicPhoneNumber { get; init; } = string.Empty;
    [Required, StringLength(100)] public string TimeZoneId { get; init; } = string.Empty;
}
