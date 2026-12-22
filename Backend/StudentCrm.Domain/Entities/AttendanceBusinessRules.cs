using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

/// <summary>
/// Provides static methods for validating attendance business rules.
/// </summary>
public static class AttendanceBusinessRules
{
    /// <summary>
    /// Validates that attendance can be recorded for the given student, class, and date.
    /// </summary>
    /// <param name="studentId">The ID of the student</param>
    /// <param name="classSectionId">The ID of the class section</param>
    /// <param name="date">The date of the session</param>
    /// <param name="enrollments">List of active enrollments</param>
    /// <param name="classSection">The class section information</param>
    /// <returns>True if attendance can be recorded, false otherwise</returns>
    public static bool CanRecordAttendance(Guid studentId, int classSectionId, DateOnly date, 
        IEnumerable<Enrollment> enrollments, ClassSection classSection)
    {
        // Check if student is actively enrolled in the class
        var isActiveEnrollment = enrollments
            .Any(e => e.StudentId == studentId && e.ClassSectionId == classSectionId && e.IsActive);
            
        if (!isActiveEnrollment)
            return false;
            
        // Check if the date is within the class session dates
        if (date < classSection.StartDate || date > classSection.EndDate)
            return false;
            
        return true;
    }
    
    /// <summary>
    /// Checks if an attendance record already exists for the same student, class, and date.
    /// </summary>
    /// <param name="studentId">The ID of the student</param>
    /// <param name="classSectionId">The ID of the class section</param>
    /// <param name="date">The date of the session</param>
    /// <param name="existingRecords">List of existing attendance records</param>
    /// <returns>True if a duplicate record exists, false otherwise</returns>
    public static bool HasDuplicateAttendanceRecord(Guid studentId, int classSectionId, DateOnly date, 
        IEnumerable<AttendanceRecord> existingRecords)
    {
        return existingRecords
            .Any(r => r.StudentId == studentId && 
                     r.ClassSectionId == classSectionId && 
                     r.Date == date);
    }
    
    /// <summary>
    /// Calculates attendance percentage and determines if student is at risk.
    /// </summary>
    /// <param name="studentId">The ID of the student</param>
    /// <param name="classSectionId">The ID of the class section</param>
    /// <param name="totalSessions">Total number of class sessions</param>
    /// <param name="attendanceRecords">List of attendance records for the student in this class</param>
    /// <returns>The attendance calculation result</returns>
    public static AttendanceCalculation CalculateAttendance(Guid studentId, int classSectionId, 
        int totalSessions, IEnumerable<AttendanceRecord> attendanceRecords)
    {
        var presentOrLateCount = attendanceRecords
            .Where(r => r.Type == AttendanceType.Present || r.Type == AttendanceType.Late)
            .Count();
            
        return new AttendanceCalculation(studentId, classSectionId, totalSessions, presentOrLateCount);
    }
}