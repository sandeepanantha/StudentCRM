using System.Security.Cryptography;
using System.Text;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Infrastructure.Security;

/// <summary>
/// PBKDF2-SHA256 password hashing with a random per-user salt.
/// Stored format: <c>PBKDF2-SHA256:&lt;iterations&gt;:&lt;base64 salt&gt;:&lt;base64 hash&gt;</c>
/// (same format used by the seed.sql sample users).
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    public const int Iterations = 100_000;
    private const int SaltSize = 32;
    private const int HashSize = 32;

    public string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be null or empty", nameof(password));

        var salt = new byte[SaltSize];
        RandomNumberGenerator.Create().GetBytes(salt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"PBKDF2-SHA256:{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        try
        {
            var parts = passwordHash.Split(':');
            if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256")
                return false;

            var iterations = int.Parse(parts[1]);
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), salt, iterations,
                HashAlgorithmName.SHA256, expected.Length);
            // Constant-time comparison.
            var diff = 0;
            for (var i = 0; i < actual.Length; i++)
                diff |= actual[i] ^ expected[i];
            return diff == 0;
        }
        catch
        {
            return false;
        }
    }
}
