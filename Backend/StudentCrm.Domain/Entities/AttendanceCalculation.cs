using System.ComponentModel.DataAnnotations;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Entities;

/// <summary>
/// Represents the calculated attendance statistics for a student in a class section.
/// </summary>
public class AttendanceCalculation
{
    public Guid StudentId { get; private set; }
    public int ClassSectionId { get; private set; }
    
    /// <summary>
    /// The total number of sessions in the class.
    /// </summary>
    public int TotalSessions { get; private set; }
    
    /// <summary>
    /// The number of sessions where the student was present or late.
    /// </summary>
    public int PresentOrLateSessions { get; private set; }
    
    /// <summary>
    /// The calculated attendance percentage (Present + Late) / TotalSessions, excluding Excused.
    /// </summary>
    public decimal AttendancePercentage { get; private set; }
    
    /// <summary>
    /// Flag indicating if the student's attendance is below the threshold (75%).
    /// </summary>
    public bool IsAtRisk { get; private set; }
    
    private AttendanceCalculation()
    {
        // For EF Core
    }
    
    public AttendanceCalculation(Guid studentId, int classSectionId, int totalSessions, int presentOrLateSessions)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        TotalSessions = totalSessions;
        PresentOrLateSessions = presentOrLateSessions;
        
        CalculateAttendance();
    }
    
    /// <summary>
    /// Recalculates the attendance statistics.
    /// </summary>
    public void Recalculate()
    {
        CalculateAttendance();
    }
    
    private void CalculateAttendance()
    {
        if (TotalSessions > 0)
        {
            AttendancePercentage = Math.Round((decimal)PresentOrLateSessions / TotalSessions * 100, 2);
        }
        else
        {
            AttendancePercentage = 0;
        }
        
        IsAtRisk = AttendancePercentage < 75;
    }
}