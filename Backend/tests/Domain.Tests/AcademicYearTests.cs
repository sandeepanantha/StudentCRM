using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class AcademicYearTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateAcademicYear()
    {
        // Arrange
        var name = "2023-2024 Academic Year";
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1));

        // Act
        var academicYear = new AcademicYear(name, startDate, endDate);

        // Assert
        Assert.AreEqual(name, academicYear.Name);
        Assert.AreEqual(startDate, academicYear.StartDate);
        Assert.AreEqual(endDate, academicYear.EndDate);
        // IsActive is only set via Update(); a newly constructed AcademicYear is inactive by default.
        Assert.IsFalse(academicYear.IsActive);
    }

    [TestMethod]
    public void Constructor_WithNullName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string name = null!;
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1));

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new AcademicYear(name, startDate, endDate));
    }

    [TestMethod]
    public void Constructor_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1));

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AcademicYear(name, startDate, endDate));
    }

    [TestMethod]
    public void Constructor_WithInvalidDateRange_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "2023-2024 Academic Year";
        var startDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1));
        var endDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AcademicYear(name, startDate, endDate));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateAcademicYear()
    {
        // Arrange
        var academicYear = new AcademicYear("2023-2024 Academic Year", 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddYears(1)));
        
        var newName = "2024-2025 Academic Year";
        var newStartDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1));
        var newEndDate = DateOnly.FromDateTime(DateTime.Now.AddYears(2));

        // Act
        academicYear.Update(newName, newStartDate, newEndDate, false);

        // Assert
        Assert.AreEqual(newName, academicYear.Name);
        Assert.AreEqual(newStartDate, academicYear.StartDate);
        Assert.AreEqual(newEndDate, academicYear.EndDate);
        Assert.IsFalse(academicYear.IsActive);
    }
}