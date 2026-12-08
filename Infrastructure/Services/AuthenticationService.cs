using Clinic.Contracts.Auth;
using Clinic.Models.Clinic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Clinic.Infrastructure.Services;

public sealed class AuthenticationService(
    ClinicDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    ILogger<AuthenticationService> logger) : IAuthenticationService
{
    public async Task<LoginResponse> LoginAsync(
        LoginRequest request, CancellationToken cancellationToken = default)
    {
        // Look up the user by email. A missing user must not be distinguishable
        // from an incorrect password, so both paths return the same result.
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            logger.LogWarning("Login attempt for unknown email {Email}.", request.Email);
            return InvalidCredentials();
        }

        // Reject locked-out accounts without revealing whether the password is correct.
        if (await userManager.IsLockedOutAsync(user))
        {
            logger.LogWarning("Login attempt for locked-out user {UserId}.", user.Id);
            return InvalidCredentials();
        }

        // Verify the password through Identity.
        var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            // Record the failed attempt and enforce lockout per Identity settings.
            await userManager.AccessFailedAsync(user);
            logger.LogWarning("Invalid password for user {UserId}.", user.Id);
            return InvalidCredentials();
        }

        // Reset the access failure count on successful password validation.
        await userManager.ResetAccessFailedCountAsync(user);

        // Reject inactive accounts.
        if (!user.IsActive)
        {
            logger.LogWarning("Login attempt for inactive user {UserId}.", user.Id);
            return new LoginResponse(LoginOutcome.AccountInactive, null, null, null, null);
        }

        // Retrieve the user's active memberships, including only active clinics.
        // ClinicId and ClinicMemberId come exclusively from the database; the
        // request never supplies them.
        var memberships = await dbContext.ClinicMembers
            .Include(membership => membership.Clinic)
            .Where(membership => membership.UserId == user.Id
                                 && membership.Status == ClinicMemberStatus.Active
                                 && membership.Clinic.IsActive)
            .ToListAsync(cancellationToken);

        if (memberships.Count == 0)
        {
            logger.LogWarning("User {UserId} has no active clinic membership.", user.Id);
            return new LoginResponse(LoginOutcome.NoActiveClinicMembership, null, null, null, null);
        }

        if (memberships.Count == 1)
        {
            var membership = memberships[0];
            var (accessToken, expiresAtUtc) = tokenService.CreateAccessToken(user, membership);
            logger.LogInformation("User {UserId} logged into clinic {ClinicId}.", user.Id, membership.ClinicId);
            return new LoginResponse(LoginOutcome.Success, accessToken, expiresAtUtc, null, null);
        }

        // Multiple active memberships: issue a short-lived selection token and
        // list the available clinics. No normal access token is issued yet.
        var selectionToken = tokenService.CreateClinicSelectionToken(user);
        var availableClinics = memberships.Select(membership => new ClinicSelection(
            membership.ClinicId,
            membership.Clinic.Name,
            membership.Id)).ToList();
        logger.LogInformation("User {UserId} must select a clinic ({ClinicCount} available).",
            user.Id, availableClinics.Count);
        return new LoginResponse(LoginOutcome.RequiresClinicSelection, null, null, selectionToken, availableClinics);
    }

    private static LoginResponse InvalidCredentials() =>
        new(LoginOutcome.InvalidCredentials, null, null, null, null);
}
