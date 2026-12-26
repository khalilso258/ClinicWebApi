namespace Clinic.Models.Clinic;

public sealed class RefreshToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid ClinicMemberId { get; set; }

    // Groups all rotated tokens belonging to one login session.
    public Guid TokenFamilyId { get; set; }

    // SHA-256 hash of the original random token.
    public string TokenHash { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    // Points to the token created during rotation.
    public Guid? ReplacedByTokenId { get; set; }

    // SQL Server optimistic concurrency protection.
    public byte[] RowVersion { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;

    public ClinicMember ClinicMember { get; set; } = null!;

    public RefreshToken? ReplacedByToken { get; set; }
}