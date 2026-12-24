using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Infrastructure.Security;

public class JwtTokenService : ITokenService
{
    private readonly string _secret;
    private readonly int _expiresMinutes;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtTokenService(string secret, int expiresMinutes = 60, string issuer = "StudentCrm", string audience = "StudentCrm")
    {
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new ArgumentException("JWT signing secret must be at least 32 bytes.", nameof(secret));
        _secret = secret;
        _expiresMinutes = expiresMinutes;
        _issuer = issuer;
        _audience = audience;
    }

    public string CreateAccessToken(User user, out DateTime expiresAt)
    {
        expiresAt = DateTime.UtcNow.AddMinutes(_expiresMinutes);
        var claims = new List<Claim>
        {
            new Claim("sub", user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        if (!string.IsNullOrWhiteSpace(user.TenantId))
        {
            claims.Add(new Claim("tenant_id", user.TenantId));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _issuer,
            Audience = _audience,
            Claims = claims.ToDictionary(c => c.Type, c => (object)c.Value),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret)), SecurityAlgorithms.HmacSha256),
            NotBefore = DateTime.UtcNow,
            Expires = expiresAt,
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
