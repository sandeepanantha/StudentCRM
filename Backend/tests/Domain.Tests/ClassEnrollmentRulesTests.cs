using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class ClassEnrollmentRulesTests
{
    [TestMethod]
    public void ValidateEnrollment_WithValidClassAndCapacity_ShouldReturnSuccess()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)))
        {
            MaxCapacity = 20
        };
        classSection.UpdateStatus(ClassStatus.Active);
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);
        var currentEnrollmentCount = 15;

        // Act
        var result = ClassEnrollmentRules.ValidateEnrollment(classSection, studentId, enrollmentDate, currentEnrollmentCount);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNull(result.Error);
    }

    [TestMethod]
    public void ValidateEnrollment_WithClassAtMaxCapacity_ShouldReturnFailure()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)))
        {
            MaxCapacity = 20
        };
        classSection.UpdateStatus(ClassStatus.Active);
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);
        var currentEnrollmentCount = 20; // At capacity

        // Act
        var result = ClassEnrollmentRules.ValidateEnrollment(classSection, studentId, enrollmentDate, currentEnrollmentCount);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Contains("maximum capacity"));
    }

    [TestMethod]
    public void ValidateEnrollment_WithArchivedClass_ShouldReturnFailure()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)));
        classSection.UpdateStatus(ClassStatus.Archived);
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);
        var currentEnrollmentCount = 15;

        // Act
        var result = ClassEnrollmentRules.ValidateEnrollment(classSection, studentId, enrollmentDate, currentEnrollmentCount);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Contains("archived"));
    }

    [TestMethod]
    public void ValidateEnrollment_WithCancelledClass_ShouldReturnFailure()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)));
        classSection.UpdateStatus(ClassStatus.Cancelled);
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);
        var currentEnrollmentCount = 15;

        // Act
        var result = ClassEnrollmentRules.ValidateEnrollment(classSection, studentId, enrollmentDate, currentEnrollmentCount);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Contains("cancelled"));
    }

    [TestMethod]
    public void CreateEnrollment_WithArchivedClass_ShouldReturnFailure()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)))
        {
            MaxCapacity = 20
        };
        classSection.UpdateStatus(ClassStatus.Archived);
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = ClassEnrollmentRules.CreateEnrollment(studentId, classSection, enrollmentDate);

        // Assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Contains("archived"));
    }

    [TestMethod]
    public void CreateEnrollment_WithUnsavedClassSection_ShouldThrowArgumentException()
    {
        // Arrange - a newly constructed ClassSection has Id = 0 (assigned by the database),
        // which fails the Enrollment constructor validation.
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)))
        {
            MaxCapacity = 20
        };
        
        var studentId = Guid.NewGuid();
        var enrollmentDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => ClassEnrollmentRules.CreateEnrollment(studentId, classSection, enrollmentDate));
    }
}