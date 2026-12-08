namespace Clinic.Contracts.Auth;

public sealed record LoginResponse(
    LoginOutcome Outcome,
    string? AccessToken,
    DateTimeOffset? ExpiresAtUtc,
    string? SelectionToken,
    IReadOnlyList<ClinicSelection>? AvailableClinics);

public sealed record ClinicSelection(
    Guid ClinicId,
    string ClinicName,
    Guid ClinicMemberId);

public enum LoginOutcome
{
    Success,
    RequiresClinicSelection,
    NoActiveClinicMembership,
    EmailNotConfirmed,
    AccountInactive,
    InvalidCredentials
}
