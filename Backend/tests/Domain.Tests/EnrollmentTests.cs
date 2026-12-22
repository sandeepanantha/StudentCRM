using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class EnrollmentTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateEnrollment()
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

    [TestMethod]
    public void Constructor_WithInvalidStudentId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.Empty;
        var classSectionId = 1;
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Enrollment(studentId, classSectionId, enrollmentDate));
    }

    [TestMethod]
    public void Constructor_WithInvalidClassSectionId_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 0;
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Enrollment(studentId, classSectionId, enrollmentDate));
    }

    [TestMethod]
    public void Constructor_WithInvalidEnrollmentDate_ShouldThrowArgumentException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var classSectionId = 1;
        var enrollmentDate = DateOnly.MinValue;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Enrollment(studentId, classSectionId, enrollmentDate));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateEnrollment()
    {
        // Arrange
        var enrollment = new Enrollment(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now));
        
        var newStudentId = Guid.NewGuid();
        var newClassSectionId = 2;
        var newEnrollmentDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        var newWithdrawalDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5));
        var newIsActive = false;

        // Act
        enrollment.Update(newStudentId, newClassSectionId, newEnrollmentDate, newWithdrawalDate, newIsActive);

        // Assert
        Assert.AreEqual(newStudentId, enrollment.StudentId);
        Assert.AreEqual(newClassSectionId, enrollment.ClassSectionId);
        Assert.AreEqual(newEnrollmentDate, enrollment.EnrollmentDate);
        Assert.AreEqual(newWithdrawalDate, enrollment.WithdrawalDate);
        Assert.IsFalse(enrollment.IsActive);
    }

    [TestMethod]
    public void Withdraw_ShouldSetWithdrawalDateAndDeactivate()
    {
        // Arrange
        var enrollment = new Enrollment(Guid.NewGuid(), 1, DateOnly.FromDateTime(DateTime.Now));
        var withdrawalDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));

        // Act
        enrollment.Withdraw(withdrawalDate);

        // Assert
        Assert.AreEqual(withdrawalDate, enrollment.WithdrawalDate);
        Assert.IsFalse(enrollment.IsActive);
    }

    [TestMethod]
    public void IsEnrolledInClass_WithMatchingClassSectionId_ShouldReturnTrue()
    {
        // Arrange
        var enrollment = new Enrollment(Guid.NewGuid(), 5, DateOnly.FromDateTime(DateTime.Now));

        // Act
        var result = enrollment.IsEnrolledInClass(5);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsEnrolledInClass_WithNonMatchingClassSectionId_ShouldReturnFalse()
    {
        // Arrange
        var enrollment = new Enrollment(Guid.NewGuid(), 5, DateOnly.FromDateTime(DateTime.Now));

        // Act
        var result = enrollment.IsEnrolledInClass(10);

        // Assert
        Assert.IsFalse(result);
    }
}