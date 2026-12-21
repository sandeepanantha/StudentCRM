namespace StudentCrm.Domain.Entities;

/// <summary>
/// Represents different types of attendance for a student in a class session.
/// </summary>
public enum AttendanceType
{
    /// <summary>
    /// Student was present for the class session.
    /// </summary>
    Present,
    
    /// <summary>
    /// Student was absent from the class session.
    /// </summary>
    Absent,
    
    /// <summary>
    /// Student was late to the class session.
    /// </summary>
    Late,
    
    /// <summary>
    /// Student was excused from the class session.
    /// </summary>
    Excused
}