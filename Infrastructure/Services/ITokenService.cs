using Clinic.Models.Clinic;

namespace Clinic.Infrastructure.Services;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAtUtc) CreateAccessToken(ApplicationUser user, ClinicMember membership);
    string CreateClinicSelectionToken(ApplicationUser user);
}
