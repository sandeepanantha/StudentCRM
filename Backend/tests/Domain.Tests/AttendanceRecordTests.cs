using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class AttendanceRecordTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateAttendanceRecord()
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
        Assert.IsNull(attendanceRecord.Notes);
    }

    [TestMethod]
    public void Constructor_WithInvalidStudentId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.Empty;
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        var type = AttendanceType.Present;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(studentId, classSectionId, date, type));
    }

    [TestMethod]
    public void Constructor_WithInvalidClassSectionId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 0;
        var date = DateOnly.FromDateTime(DateTime.Now);
        var type = AttendanceType.Present;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(studentId, classSectionId, date, type));
    }

    [TestMethod]
    public void Constructor_WithInvalidDate_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.MinValue;
        var type = AttendanceType.Present;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(studentId, classSectionId, date, type));
    }

    [TestMethod]
    public void Constructor_WithInvalidAttendanceType_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var date = DateOnly.FromDateTime(DateTime.Now);
        var type = (AttendanceType)999; // Invalid enum value

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AttendanceRecord(studentId, classSectionId, date, type));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateAttendanceRecord()
    {
        // Arrange
        var attendanceRecord = new AttendanceRecord(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now), AttendanceType.Present);
        var newStudentId = Guid.NewGuid();
        var newClassSectionId = 2;
        var newDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        var newType = AttendanceType.Absent;

        // Act
        attendanceRecord.Update(newStudentId, newClassSectionId, newDate, newType, "Test notes");

        // Assert
        Assert.AreEqual(newStudentId, attendanceRecord.StudentId);
        Assert.AreEqual(newClassSectionId, attendanceRecord.ClassSectionId);
        Assert.AreEqual(newDate, attendanceRecord.Date);
        Assert.AreEqual(newType, attendanceRecord.Type);
        Assert.AreEqual("Test notes", attendanceRecord.Notes);
    }

    [TestMethod]
    public void Type_Property_ShouldReflectAttendanceType()
    {
        // Arrange & Act
        var presentRecord = new AttendanceRecord(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now), AttendanceType.Present);
        var absentRecord = new AttendanceRecord(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now), AttendanceType.Absent);
        var lateRecord = new AttendanceRecord(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now), AttendanceType.Late);
        var excusedRecord = new AttendanceRecord(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now), AttendanceType.Excused);

        // Assert
        Assert.AreEqual(AttendanceType.Present, presentRecord.Type);
        Assert.AreEqual(AttendanceType.Absent, absentRecord.Type);
        Assert.AreEqual(AttendanceType.Late, lateRecord.Type);
        Assert.AreEqual(AttendanceType.Excused, excusedRecord.Type);
    }
}