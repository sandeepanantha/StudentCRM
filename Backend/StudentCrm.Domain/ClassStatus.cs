namespace StudentCrm.Domain;

/// <summary>
/// Represents the status of a class section.
/// </summary>
public enum ClassStatus
{
    /// <summary>
    /// The class is active and accepting enrollments.
    /// </summary>
    Active,
    
    /// <summary>
    /// The class has been archived and is no longer accepting enrollments.
    /// </summary>
    Archived,
    
    /// <summary>
    /// The class has been cancelled and is no longer accepting enrollments.
    /// </summary>
    Cancelled
}