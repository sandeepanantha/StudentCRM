namespace StudentCrm.Domain.Entities;

/// <summary>Aggregate roots whose concurrent edits must not overwrite each other.
/// Version starts at 1 and increments on every successful update; writers must
/// present the version they read.</summary>
public interface IVersionedEntity
{
    long Version { get; set; }
}
