using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class StudentTests
{
    [TestMethod]
    public void Constructor_ShouldInitializeProperties()
    {
        // Act
        var student = new Student();

        // Assert
        Assert.AreNotEqual(Guid.Empty, student.Id);
        Assert.AreEqual(string.Empty, student.FirstName);
        Assert.AreEqual(string.Empty, student.LastName);
        Assert.AreEqual(string.Empty, student.Email);
        Assert.IsTrue(student.IsActive);
        Assert.IsNull(student.GradeLevelId);
        Assert.IsFalse(student.IsGraduated);
    }

    [TestMethod]
    public void PromoteToGradeLevel_ShouldSetGradeLevelId()
    {
        // Arrange
        var student = new Student();

        // Act
        student.PromoteToGradeLevel(5);

        // Assert
        Assert.AreEqual(5, student.GradeLevelId);
    }

    [TestMethod]
    public void MarkAsGraduated_ShouldSetIsGraduated()
    {
        // Arrange
        var student = new Student();

        // Act
        student.MarkAsGraduated();

        // Assert
        Assert.IsTrue(student.IsGraduated);
    }
}