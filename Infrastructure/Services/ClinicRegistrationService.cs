using Clinic.Contracts.Auth;
using Clinic.Models.Clinic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Clinic.Infrastructure.Services;

public sealed class ClinicRegistrationService(
    ClinicDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    IConfirmationEmailSender emailSender,
    ILogger<ClinicRegistrationService> logger) : IClinicRegistrationService
{
    public async Task<RegisterAdminResponse> RegisterAdminAsync(
        RegisterAdminRequest request, CancellationToken cancellationToken = default)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
            throw new EmailAlreadyRegisteredException();

var activePermissions = await dbContext.Permissions
    .Where(permission => permission.IsActive)
    .ToListAsync(cancellationToken);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            FirstName = request.FirstName,
            LastName = request.LastName,
            TimeZoneId = request.TimeZoneId ?? "UTC",
            CreatedAtUtc = DateTime.UtcNow,
            IsActive = true
        };

        var identityResult = await userManager.CreateAsync(user, request.Password);
        if (!identityResult.Succeeded)
            throw new IdentityRegistrationException(identityResult.Errors);

        var now = DateTime.UtcNow;
        var clinic = new Clinic.Models.Clinic.Clinic
        {
            Id = Guid.NewGuid(),
            Name = request.ClinicName,
            Address = request.ClinicAddress,
            PhoneNumber = request.ClinicPhoneNumber,
            TimeZoneId = request.TimeZoneId??"UTC",
            IsActive = true,
            CreatedAtUtc = now
        };
        var member = new ClinicMember
        {
            Id = Guid.NewGuid(), Clinic = clinic, User = user,
            Status = ClinicMemberStatus.Active, JoinedAtUtc = now, CreatedAtUtc = now
        };
        var adminRole = new ClinicRole
        {
            Id = Guid.NewGuid(), Clinic = clinic, Name = "Admin", NormalizedName = "ADMIN",
            Description = "Clinic administrator", IsSystemRole = true,
            IsActive = true, CreatedAtUtc = now
        };
        dbContext.Clinics.Add(clinic);
        dbContext.ClinicMembers.Add(member);
        dbContext.ClinicRoles.Add(adminRole);
        dbContext.ClinicRolePermissions.AddRange(activePermissions.Select(permission => new ClinicRolePermission
        {
            ClinicId = clinic.Id, RoleId = adminRole.Id, PermissionId = permission.Id, GrantedAtUtc = now
        }));
        dbContext.ClinicMemberRoles.Add(new ClinicMemberRole
        {
            ClinicId = clinic.Id, ClinicMemberId = member.Id, RoleId = adminRole.Id, AssignedAtUtc = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        try
        {
            await emailSender.SendAsync(user.Email!, token, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Failed to send confirmation email to {Email}; registration completed without email.", user.Email);
        }

        return new RegisterAdminResponse(user.Id, clinic.Id, user.Email!, clinic.Name, true);
    }
}

public sealed class EmailAlreadyRegisteredException : Exception;

public sealed class IdentityRegistrationException(IEnumerable<IdentityError> errors)
    : Exception("The account could not be created.")
{
    public IEnumerable<IdentityError> Errors { get; } = errors;
}
