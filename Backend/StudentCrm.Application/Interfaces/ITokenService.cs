using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface ITokenService
{
    /// <summary>Creates a signed access token for <paramref name="user"/>.</summary>
    string CreateAccessToken(User user, out DateTime expiresAt);
}
