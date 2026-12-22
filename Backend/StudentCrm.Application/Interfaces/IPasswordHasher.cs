namespace StudentCrm.Application.Interfaces;

/// <summary>
/// Hashes and verifies passwords. Implementations must never store or
/// return plain-text passwords.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
