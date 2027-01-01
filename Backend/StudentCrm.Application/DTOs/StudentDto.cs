namespace StudentCrm.Application.DTOs;

public record CreateStudentRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public DateTime EnrollmentDate { get; init; } = DateTime.UtcNow;
    public bool IsActive { get; init; } = true;
}

public record UpdateStudentRequest
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public DateTime? EnrollmentDate { get; init; }
    public bool? IsActive { get; init; }
    /// <summary>Version the client read; stale values are rejected with 409.</summary>
    public long? Version { get; init; }
}

public record StudentResponse
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime EnrollmentDate { get; init; }
    public bool IsActive { get; init; }
    public long Version { get; init; }
}
