namespace StudentCrm.Application.DTOs;

public record RegisterUserRequest
{
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Password { get; init; }
    // Deliberately ignored: self-registration always creates a Student.
    // Admin/Instructor accounts are seeded or created by an admin.
    public string? Role { get; init; }
}

public record LoginRequest
{
    /// <summary>Username or email (case-insensitive).</summary>
    public required string UsernameOrEmail { get; init; }
    public required string Password { get; init; }
}

public record UserResponse
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
    public UserResponse User { get; init; } = null!;
}
