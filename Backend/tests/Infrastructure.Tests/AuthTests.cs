using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class PasswordHasherTests
{
    [TestMethod]
    public void HashAndVerify_RoundTrips()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("Password123!");

        Assert.IsTrue(hash.StartsWith("PBKDF2-SHA256:"));
        Assert.IsTrue(hasher.Verify("Password123!", hash));
        Assert.IsFalse(hasher.Verify("wrong", hash));
    }

    [TestMethod]
    public void Hash_UsesUniqueSalt()
    {
        var hasher = new PasswordHasher();
        Assert.AreNotEqual(hasher.Hash("Password123!"), hasher.Hash("Password123!"));
    }

    [TestMethod]
    public void Verify_MalformedHash_ReturnsFalse()
    {
        Assert.IsFalse(new PasswordHasher().Verify("Password123!", "not-a-hash"));
    }
}

[TestClass]
public class JwtTokenServiceTests
{
    [TestMethod]
    public void CreateAccessToken_CanBeValidated()
    {
        const string secret = "test-secret-that-is-at-least-32-bytes-long";
        var service = new JwtTokenService(secret, expiresMinutes: 60);
        var user = new User("alice", "alice@example.test", "Alice", "Johnson", "hash", UserRole.Student);

        var token = service.CreateAccessToken(user, out var expiresAt);
        Assert.IsTrue(expiresAt > DateTime.UtcNow);

        var handler = new JsonWebTokenHandler();
        var validated = handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidIssuer = "StudentCrm",
            ValidAudience = "StudentCrm",
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secret)),
            ValidateIssuer = true,
            ValidateAudience = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromMinutes(5)
        });

        Assert.AreEqual(user.Id.ToString(), validated.Claims.First(c => c.Key == "sub").Value);
        Assert.AreEqual("Student", validated.Claims.First(c => c.Key == System.Security.Claims.ClaimTypes.Role).Value);
    }
}

[TestClass]
public class UserRepositoryTests
{
    [TestMethod]
    public async Task AddAndFindByUsernameOrEmail_IsCaseInsensitive()
    {
        using var db = new InfrastructureTestDb();
        var repo = new UserRepository(db.Context);
        var hasher = new PasswordHasher();

        var user = await repo.AddAsync(new User("Alice", "alice@example.test", "Alice", "Johnson",
            hasher.Hash("Password123!"), UserRole.Student));

        Assert.IsTrue(await repo.GetByUsernameOrEmailAsync("ALICE") is not null);
        Assert.IsTrue(await repo.GetByUsernameOrEmailAsync("alice@example.test") is not null);
        Assert.IsTrue(hasher.Verify("Password123!", user.PasswordHash));
        Assert.IsNull(await repo.GetByUsernameOrEmailAsync("nobody"));
    }
}
