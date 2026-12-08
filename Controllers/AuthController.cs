using Clinic.Contracts.Auth;
using Clinic.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IClinicRegistrationService registrationService,
    IAuthenticationService authenticationService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register-admin")]
    [ProducesResponseType<RegisterAdminResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterAdminResponse>> RegisterAdmin(
        [FromBody] RegisterAdminRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await registrationService.RegisterAdminAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (EmailAlreadyRegisteredException)
        {
            return Conflict(new { error = "An account with this email already exists." });
        }
        catch (IdentityRegistrationException exception)
        {
            return BadRequest(new { errors = exception.Errors.Select(error => new { error.Code, error.Description }) });
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await authenticationService.LoginAsync(request, cancellationToken);

        return response.Outcome switch
        {
            LoginOutcome.Success or LoginOutcome.RequiresClinicSelection => Ok(response),
            LoginOutcome.InvalidCredentials => Unauthorized(response),
            _ => StatusCode(StatusCodes.Status403Forbidden, response)
        };
    }
}
