namespace StudentCrm.Application.DTOs;

public record CreateClassSectionRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required int AcademicYearId { get; init; }
    public required int GradeLevelId { get; init; }
    public int? InstructorId { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
}

public record UpdateClassSectionRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public int? AcademicYearId { get; init; }
    public int? GradeLevelId { get; init; }
    public int? InstructorId { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool? IsActive { get; init; }
}

public record ClassSectionResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int AcademicYearId { get; init; }
    public int GradeLevelId { get; init; }
    public int? InstructorId { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public bool IsActive { get; init; }
}