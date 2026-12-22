namespace StudentCrm.Application.DTOs;

public record BulkGradeRequest
{
    public required int ClassSectionId { get; init; }
    public required string AssignmentName { get; init; }
    public required DateOnly Date { get; init; }
    public required List<BulkGradeEntry> Entries { get; init; } = new();
}

public record BulkGradeEntry
{
    public required Guid StudentId { get; init; }
    public decimal? Score { get; init; }
    public string? LetterGrade { get; init; }
    public string? Notes { get; init; }
}