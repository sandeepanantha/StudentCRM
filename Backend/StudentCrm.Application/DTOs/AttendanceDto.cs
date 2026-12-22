namespace StudentCrm.Application.DTOs;

public record CreateAttendanceRequest
{
    public required Guid StudentId { get; init; }
    public required int ClassSectionId { get; init; }
    public required DateOnly Date { get; init; }
    public required bool IsPresent { get; init; }
    public required bool IsExcused { get; init; }
    public string? Notes { get; init; }
}

public record UpdateAttendanceRequest
{
    public Guid? StudentId { get; init; }
    public int? ClassSectionId { get; init; }
    public DateOnly? Date { get; init; }
    public bool? IsPresent { get; init; }
    public bool? IsExcused { get; init; }
    public string? Notes { get; init; }
}

public record AttendanceResponse
{
    public int Id { get; init; }
    public Guid StudentId { get; init; }
    public int ClassSectionId { get; init; }
    public DateOnly Date { get; init; }
    public bool IsPresent { get; init; }
    public bool IsExcused { get; init; }
    public string? Notes { get; init; }
}

public record BulkAttendanceRequest
{
    public required DateOnly Date { get; init; }
    public required int ClassSectionId { get; init; }
    public required List<BulkAttendanceEntry> Entries { get; init; } = new();
}

public record BulkAttendanceEntry
{
    public required Guid StudentId { get; init; }
    public required bool IsPresent { get; init; }
    public required bool IsExcused { get; init; }
    public string? Notes { get; init; }
}