namespace Clinic.Contracts.Auth;

public sealed record RegisterAdminResponse(
    Guid UserId,
    Guid ClinicId,
    string Email,
    string ClinicName,
    bool RequiresEmailConfirmation);
