namespace StudentCrm.Application.DTOs;

public record CreateInstructorRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? MiddleName { get; init; }
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
}

public record UpdateInstructorRequest
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? MiddleName { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
    /// <summary>Version the client read; stale values are rejected with 409.</summary>
    public long? Version { get; init; }
}

public record InstructorResponse
{
    public int Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? MiddleName { get; init; }
    public string Email { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
    public long Version { get; init; }
}