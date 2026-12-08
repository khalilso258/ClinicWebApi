using Clinic.Contracts.Auth;

namespace Clinic.Infrastructure.Services;

public interface IAuthenticationService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request, CancellationToken cancellationToken = default);
}
