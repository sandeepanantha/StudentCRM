using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class GradeEntryTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateGradeEntry()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var assignmentName = "Midterm Exam";
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var gradeEntry = new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date);

        // Assert
        Assert.AreEqual(studentId, gradeEntry.StudentId);
        Assert.AreEqual(classSectionId, gradeEntry.ClassSectionId);
        Assert.AreEqual(assignmentName, gradeEntry.AssignmentName);
        Assert.AreEqual(score, gradeEntry.Score);
        Assert.AreEqual(letterGrade, gradeEntry.LetterGrade);
        Assert.AreEqual(date, gradeEntry.Date);
        Assert.IsNull(gradeEntry.Notes);
    }

    [TestMethod]
    public void Constructor_WithNullAssignmentName_ShouldThrowArgumentNullException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        string assignmentName = null!;
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date));
    }

    [TestMethod]
    public void Constructor_WithEmptyAssignmentName_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var assignmentName = "";
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date));
    }

    [TestMethod]
    public void Constructor_WithInvalidStudentId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.Empty;
        var classSectionId = 1;
        var assignmentName = "Midterm Exam";
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date));
    }

    [TestMethod]
    public void Constructor_WithInvalidClassSectionId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 0;
        var assignmentName = "Midterm Exam";
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date));
    }

    [TestMethod]
    public void Constructor_WithInvalidDate_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var assignmentName = "Midterm Exam";
        var score = 85.5m;
        var letterGrade = "B";
        var date = DateOnly.MinValue;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new GradeEntry(studentId, classSectionId, assignmentName, score, letterGrade, date));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateGradeEntry()
    {
        // Arrange
        var gradeEntry = new GradeEntry(Guid.NewGuid(), 1, "Midterm Exam", 85.5m, "B",
            DateOnly.FromDateTime(DateTime.Now));

        var newStudentId = Guid.NewGuid();
        var newClassSectionId = 2;
        var newAssignmentName = "Final Exam";
        var newScore = 92.0m;
        var newLetterGrade = "A";
        var newDate = DateOnly.FromDateTime(DateTime.Now.AddDays(2));
        var newNotes = "Excellent performance";

        // Act
        gradeEntry.Update(newStudentId, newClassSectionId, newAssignmentName, newScore, newLetterGrade, newDate, newNotes);

        // Assert
        Assert.AreEqual(newStudentId, gradeEntry.StudentId);
        Assert.AreEqual(newClassSectionId, gradeEntry.ClassSectionId);
        Assert.AreEqual(newAssignmentName, gradeEntry.AssignmentName);
        Assert.AreEqual(newScore, gradeEntry.Score);
        Assert.AreEqual(newLetterGrade, gradeEntry.LetterGrade);
        Assert.AreEqual(newDate, gradeEntry.Date);
        Assert.AreEqual(newNotes, gradeEntry.Notes);
    }
}