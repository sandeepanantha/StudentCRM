namespace StudentCrm.Application.DTOs;

public record CreateGradeRequest
{
    public required Guid StudentId { get; init; }
    public required int ClassSectionId { get; init; }
    public required string AssignmentName { get; init; }
    public decimal? Score { get; init; }
    public string? LetterGrade { get; init; }
    public required DateOnly Date { get; init; }
    public string? Notes { get; init; }
}

public record UpdateGradeRequest
{
    public Guid? StudentId { get; init; }
    public int? ClassSectionId { get; init; }
    public string? AssignmentName { get; init; }
    public decimal? Score { get; init; }
    public string? LetterGrade { get; init; }
    public DateOnly? Date { get; init; }
    public string? Notes { get; init; }
    /// <summary>Version the client read; stale values are rejected with 409.</summary>
    public long? Version { get; init; }
}

public record GradeResponse
{
    public int Id { get; init; }
    public Guid StudentId { get; init; }
    public int ClassSectionId { get; init; }
    public string AssignmentName { get; init; } = string.Empty;
    public decimal? Score { get; init; }
    public string? LetterGrade { get; init; }
    public DateOnly Date { get; init; }
    public string? Notes { get; init; }
    public long Version { get; init; }
}