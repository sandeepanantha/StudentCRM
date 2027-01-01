namespace StudentCrm.Domain.Exceptions;

/// <summary>Thrown when a write presents a stale Version (the row changed after
/// the caller read it). Carries the current version so callers can re-read,
/// merge and retry instead of overwriting. Maps to HTTP 409 (body version) or
/// 412 (If-Match ETag). Upper layers catch this, never raw EF Core
/// DbUpdateConcurrencyException.</summary>
public class ConcurrencyConflictException : Exception
{
    public string EntityType { get; }
    public string EntityId { get; }
    public long ExpectedVersion { get; }
    public long CurrentVersion { get; }

    public ConcurrencyConflictException(string entityType, object entityId,
        long expectedVersion, long currentVersion)
        : base($"Concurrency conflict on {entityType} {entityId}: expected version {expectedVersion}, but current version is {currentVersion}.")
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        EntityId = entityId?.ToString() ?? throw new ArgumentNullException(nameof(entityId));
        ExpectedVersion = expectedVersion;
        CurrentVersion = currentVersion;
    }

}
