using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Clinic.Models.Clinic;
using ClinicEntity = global::Clinic.Models.Clinic.Clinic;

public class ClinicDbContext
    : IdentityUserContext<ApplicationUser, Guid>
{
    public ClinicDbContext(
        DbContextOptions<ClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClinicEntity> Clinics => Set<ClinicEntity>();

    public DbSet<ClinicMember> ClinicMembers => Set<ClinicMember>();

    public DbSet<ClinicRole> ClinicRoles => Set<ClinicRole>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<ClinicMemberRole> ClinicMemberRoles
        => Set<ClinicMemberRole>();

    public DbSet<ClinicPatientNumberCounter> ClinicPatientNumberCounters
        => Set<ClinicPatientNumberCounter>();

    public DbSet<ClinicRolePermission> ClinicRolePermissions
        => Set<ClinicRolePermission>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ClinicDbContext).Assembly);
    }
}
