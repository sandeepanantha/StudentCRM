using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class BasicTests
{
    [TestMethod]
    public void TestAttendanceRecordCreation()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        var type = AttendanceType.Present;

        // Act
        var attendanceRecord = new AttendanceRecord(studentId, classSectionId, date, type);

        // Assert
        Assert.AreEqual(studentId, attendanceRecord.StudentId);
        Assert.AreEqual(classSectionId, attendanceRecord.ClassSectionId);
        Assert.AreEqual(date, attendanceRecord.Date);
        Assert.AreEqual(type, attendanceRecord.Type);
        Assert.AreEqual(AttendanceType.Present, attendanceRecord.Type);
    }

    [TestMethod]
    public void TestClassSectionCreation()
    {
        // Arrange
        var name = "Mathematics 101";
        var description = "Introductory mathematics course";
        var academicYearId = 1;
        var gradeLevelId = 1;
        var instructorId = 1;
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(30));

        // Act
        var classSection = new ClassSection(name, description, academicYearId, gradeLevelId, instructorId, startDate, endDate);

        // Assert
        Assert.AreEqual(name, classSection.Name);
        Assert.AreEqual(description, classSection.Description);
        Assert.AreEqual(academicYearId, classSection.AcademicYearId);
        Assert.AreEqual(gradeLevelId, classSection.GradeLevelId);
        Assert.AreEqual(instructorId, classSection.InstructorId);
        Assert.AreEqual(startDate, classSection.StartDate);
        Assert.AreEqual(endDate, classSection.EndDate);
    }

    [TestMethod]
    public void TestEnrollmentCreation()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var enrollment = new Enrollment(studentId, classSectionId, enrollmentDate);

        // Assert
        Assert.AreEqual(studentId, enrollment.StudentId);
        Assert.AreEqual(classSectionId, enrollment.ClassSectionId);
        Assert.AreEqual(enrollmentDate, enrollment.EnrollmentDate);
        Assert.IsNull(enrollment.WithdrawalDate);
        Assert.IsTrue(enrollment.IsActive);
    }
}