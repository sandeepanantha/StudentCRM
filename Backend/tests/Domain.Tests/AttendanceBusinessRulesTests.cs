using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class AttendanceBusinessRulesTests
{
    [TestMethod]
    public void CanRecordAttendance_WithActiveEnrollmentAndValidDate_ShouldReturnTrue()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        
        var enrollments = new List<Enrollment>
        {
            new Enrollment(studentId, classSectionId, DateOnly.FromDateTime(DateTime.Now.AddDays(-1)))
        };
        
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now.AddDays(-5)), DateOnly.FromDateTime(DateTime.Now.AddDays(5)));

        // Act
        var result = AttendanceBusinessRules.CanRecordAttendance(studentId, classSectionId, date, enrollments, classSection);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CanRecordAttendance_WithDateOutsideClassDates_ShouldReturnFalse()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now.AddDays(10)); // Outside class dates
        
        var enrollments = new List<Enrollment>
        {
            new Enrollment(studentId, classSectionId, DateOnly.FromDateTime(DateTime.Now.AddDays(-1)))
        };
        
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now.AddDays(-5)), DateOnly.FromDateTime(DateTime.Now.AddDays(5)));

        // Act
        var result = AttendanceBusinessRules.CanRecordAttendance(studentId, classSectionId, date, enrollments, classSection);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void HasDuplicateAttendanceRecord_WithExistingRecord_ShouldReturnTrue()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        
        var existingRecords = new List<AttendanceRecord>
        {
            new AttendanceRecord(studentId, classSectionId, date, AttendanceType.Present)
        };

        // Act
        var result = AttendanceBusinessRules.HasDuplicateAttendanceRecord(studentId, classSectionId, date, existingRecords);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void HasDuplicateAttendanceRecord_WithNoExistingRecord_ShouldReturnFalse()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        
        var existingRecords = new List<AttendanceRecord>
        {
            new AttendanceRecord(Guid.NewGuid(), 1, date, AttendanceType.Present) // Different student ID
        };

        // Act
        var result = AttendanceBusinessRules.HasDuplicateAttendanceRecord(studentId, classSectionId, date, existingRecords);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CalculateAttendance_WithValidData_ShouldCalculateCorrectly()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var totalSessions = 10;
        
        var attendanceRecords = new List<AttendanceRecord>
        {
            new AttendanceRecord(studentId, classSectionId, DateOnly.FromDateTime(DateTime.Now.AddDays(-1)), AttendanceType.Present),
            new AttendanceRecord(studentId, classSectionId, DateOnly.FromDateTime(DateTime.Now.AddDays(-2)), AttendanceType.Late),
            new AttendanceRecord(studentId, classSectionId, DateOnly.FromDateTime(DateTime.Now.AddDays(-3)), AttendanceType.Absent)
        };

        // Act
        var result = AttendanceBusinessRules.CalculateAttendance(studentId, classSectionId, totalSessions, attendanceRecords);

        // Assert
        Assert.AreEqual(studentId, result.StudentId);
        Assert.AreEqual(classSectionId, result.ClassSectionId);
        Assert.AreEqual(totalSessions, result.TotalSessions);
        Assert.AreEqual(2, result.PresentOrLateSessions); // Present + Late = 2
        Assert.AreEqual(20m, result.AttendancePercentage); // 2/10 * 100 = 20%
        Assert.IsTrue(result.IsAtRisk); // 20% < 75% so at risk
    }

    [TestMethod]
    public void CalculateAttendance_WithZeroTotalSessions_ShouldCalculateCorrectly()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var totalSessions = 0;
        
        var attendanceRecords = new List<AttendanceRecord>();

        // Act
        var result = AttendanceBusinessRules.CalculateAttendance(studentId, classSectionId, totalSessions, attendanceRecords);

        // Assert
        Assert.AreEqual(0m, result.AttendancePercentage);
        // The domain flags IsAtRisk whenever the percentage is below 75%, including 0% with no sessions.
        Assert.IsTrue(result.IsAtRisk);
    }
}