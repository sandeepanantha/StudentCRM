using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

/// <summary>
/// A login account for the system. Passwords are never stored in plain text:
/// <see cref="PasswordHash"/> must be the output of a password hasher
/// (e.g. PBKDF2-SHA256) — see Infrastructure/Security/PasswordHasher.
/// </summary>
public class User : IMustHaveTenant
{
    public int Id { get; private set; }

    [Required]
    public string Username { get; private set; } = string.Empty;

    [Required]
    public string Email { get; private set; } = string.Empty;

    [Required]
    public string FirstName { get; private set; } = string.Empty;

    [Required]
    public string LastName { get; private set; } = string.Empty;

    [Required]
    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public string TenantId { get; set; } = string.Empty;

    private User()
    {
        // For EF Core
    }

    public User(string username, string email, string firstName, string lastName,
        string passwordHash, UserRole role, bool isActive = true, DateTime? createdAt = null)
    {
        Username = username?.Trim() ?? throw new ArgumentNullException(nameof(username));
        // Normalize email so lookups / unique index are case-insensitive.
        Email = (email?.Trim().ToLowerInvariant()) ?? throw new ArgumentNullException(nameof(email));
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        Role = role;
        IsActive = isActive;
        CreatedAt = createdAt ?? DateTime.UtcNow;
        Validate();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Username))
            throw new ArgumentException("Username cannot be null or empty", nameof(Username));
        if (string.IsNullOrWhiteSpace(Email))
            throw new ArgumentException("Email cannot be null or empty", nameof(Email));
        if (string.IsNullOrWhiteSpace(FirstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(FirstName));
        if (string.IsNullOrWhiteSpace(LastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(LastName));
        if (string.IsNullOrWhiteSpace(PasswordHash))
            throw new ArgumentException("Password hash cannot be null or empty", nameof(PasswordHash));
    }
}
