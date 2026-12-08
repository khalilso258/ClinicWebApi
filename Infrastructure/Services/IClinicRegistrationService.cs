using Clinic.Contracts.Auth;

namespace Clinic.Infrastructure.Services;

public interface IClinicRegistrationService
{
    Task<RegisterAdminResponse> RegisterAdminAsync(RegisterAdminRequest request, CancellationToken cancellationToken = default);
}
