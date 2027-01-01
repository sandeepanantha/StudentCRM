namespace StudentCrm.Domain.Entities;

/// <summary>A time-slot booking for an instructor (optionally a student) in a tenant.
/// Invariant: StartTime &lt; EndTime; no overlap for the same instructor/student
/// in the same tenant (enforced by the PostgreSQL exclusion constraint).</summary>
public class Booking : IMustHaveTenant
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    public int InstructorId { get; private set; }
    public Guid? StudentId { get; private set; }
    public DateTimeOffset StartTime { get; private set; }
    public DateTimeOffset EndTime { get; private set; }
    public string? IdempotencyKey { get; private set; }

    private Booking() { }

    public Booking(int instructorId, Guid? studentId, DateTimeOffset startTime,
        DateTimeOffset endTime, string? idempotencyKey = null)
    {
        InstructorId = instructorId;
        StudentId = studentId;
        StartTime = startTime;
        EndTime = endTime;
        IdempotencyKey = idempotencyKey;
        Validate();
    }

    private void Validate()
    {
        if (InstructorId <= 0)
            throw new ArgumentException("Instructor ID must be greater than zero", nameof(InstructorId));
        if (StartTime >= EndTime)
            throw new ArgumentException("Start time must be before end time", nameof(StartTime));
    }

    /// <summary>Half-open interval overlap: [StartTime, EndTime).</summary>
    public bool Overlaps(DateTimeOffset start, DateTimeOffset end) =>
        StartTime < end && EndTime > start;
}
