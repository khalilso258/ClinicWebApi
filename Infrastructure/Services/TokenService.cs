using Clinic.Models.Clinic;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Clinic.Infrastructure.Services;

public sealed class TokenService(IConfiguration configuration) : ITokenService
{
    private readonly string _key = configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("JWT signing key is missing.");
    private readonly string _issuer = configuration["Jwt:Issuer"] ?? "Clinic";
    private readonly string _audience = configuration["Jwt:Audience"] ?? "Clinic";
    private readonly int _accessTokenExpirationMinutes = int.TryParse(
        configuration["Jwt:AccessTokenExpirationMinutes"], out var accessExpiration)
        ? accessExpiration : 60;
    private readonly int _selectionTokenExpirationMinutes = int.TryParse(
        configuration["Jwt:SelectionTokenExpirationMinutes"], out var selectionExpiration)
        ? selectionExpiration : 10;

    public (string Token, DateTimeOffset ExpiresAtUtc) CreateAccessToken(
        ApplicationUser user, ClinicMember membership)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_accessTokenExpirationMinutes);
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("clinic_id", membership.ClinicId.ToString()),
            new Claim("clinic_member_id", membership.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now, TimeSpan.Zero).ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            _issuer,
            _audience,
            claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        return (new JwtSecurityTokenHandler().WriteToken(token),
            new DateTimeOffset(expiresAt, TimeSpan.Zero));
    }

    public string CreateClinicSelectionToken(ApplicationUser user)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_selectionTokenExpirationMinutes);
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("purpose", "clinic_selection"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now, TimeSpan.Zero).ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            _issuer,
            _audience,
            claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
