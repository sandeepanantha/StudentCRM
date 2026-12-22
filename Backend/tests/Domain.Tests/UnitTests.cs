using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class UnitTests
{
    [TestMethod]
    public void TestAttendanceRecordCreation()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        var type = AttendanceType.Present;

        // Act - This will throw an exception if validation fails
        var attendanceRecord = new AttendanceRecord(studentId, classSectionId, date, type);

        // Assert
        Assert.IsNotNull(attendanceRecord);
        Assert.AreEqual(studentId, attendanceRecord.StudentId);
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

        // Act - This will throw an exception if validation fails
        var classSection = new ClassSection(name, description, academicYearId, gradeLevelId, instructorId, startDate, endDate);

        // Assert
        Assert.IsNotNull(classSection);
        Assert.AreEqual(name, classSection.Name);
    }

    [TestMethod]
    public void TestEnrollmentCreation()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act - This will throw an exception if validation fails
        var enrollment = new Enrollment(studentId, classSectionId, enrollmentDate);

        // Assert
        Assert.IsNotNull(enrollment);
        Assert.AreEqual(studentId, enrollment.StudentId);
    }

    [TestMethod]
    public void TestStudentCreation()
    {
        // Act
        var student = new Student();

        // Assert
        Assert.IsNotNull(student);
        Assert.IsTrue(student.IsActive);
    }
}