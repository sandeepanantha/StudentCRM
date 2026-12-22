using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class ClassSectionTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateClassSection()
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
        // IsActive is only set via Update(); a newly constructed ClassSection is inactive by default.
        Assert.IsFalse(classSection.IsActive);
        Assert.AreEqual(ClassStatus.Active, classSection.Status);
    }

    [TestMethod]
    public void Constructor_WithNullName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string name = null!;
        var description = "Introductory mathematics course";
        var academicYearId = 1;
        var gradeLevelId = 1;
        var instructorId = 1;
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(30));

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new ClassSection(name, description, academicYearId, gradeLevelId, instructorId, startDate, endDate));
    }

    [TestMethod]
    public void Constructor_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var description = "Introductory mathematics course";
        var academicYearId = 1;
        var gradeLevelId = 1;
        var instructorId = 1;
        var startDate = DateOnly.FromDateTime(DateTime.Now);
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(30));

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ClassSection(name, description, academicYearId, gradeLevelId, instructorId, startDate, endDate));
    }

    [TestMethod]
    public void Constructor_WithInvalidDateRange_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Mathematics 101";
        var description = "Introductory mathematics course";
        var academicYearId = 1;
        var gradeLevelId = 1;
        var instructorId = 1;
        var startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        var endDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ClassSection(name, description, academicYearId, gradeLevelId, instructorId, startDate, endDate));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateClassSection()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, 1, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)));
        
        var newName = "Advanced Mathematics";
        var newDescription = "Advanced mathematics course";
        var newAcademicYearId = 2;
        var newGradeLevelId = 2;
        var newInstructorId = 2;
        var newStartDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        var newEndDate = DateOnly.FromDateTime(DateTime.Now.AddDays(60));

        // Act
        classSection.Update(newName, newDescription, newAcademicYearId, newGradeLevelId, newInstructorId, newStartDate, newEndDate, false);

        // Assert
        Assert.AreEqual(newName, classSection.Name);
        Assert.AreEqual(newDescription, classSection.Description);
        Assert.AreEqual(newAcademicYearId, classSection.AcademicYearId);
        Assert.AreEqual(newGradeLevelId, classSection.GradeLevelId);
        Assert.AreEqual(newInstructorId, classSection.InstructorId);
        Assert.AreEqual(newStartDate, classSection.StartDate);
        Assert.AreEqual(newEndDate, classSection.EndDate);
        Assert.IsFalse(classSection.IsActive);
    }

    [TestMethod]
    public void AssignInstructor_ShouldSetInstructorId()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)));

        // Act
        classSection.AssignInstructor(5);

        // Assert
        Assert.AreEqual(5, classSection.InstructorId);
    }

    [TestMethod]
    public void IsValidSessionDate_WithValidDate_ShouldReturnTrue()
    {
        // Arrange
        var startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            startDate, endDate);
        
        var validDate = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = classSection.IsValidSessionDate(validDate);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsValidSessionDate_WithInvalidDate_ShouldReturnFalse()
    {
        // Arrange
        var startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-5));
        var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            startDate, endDate);
        
        var invalidDate = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = classSection.IsValidSessionDate(invalidDate);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void UpdateStatus_ShouldUpdateClassStatus()
    {
        // Arrange
        var classSection = new ClassSection("Mathematics 101", "Introductory mathematics course", 1, 1, null, 
            DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(30)));

        // Act
        classSection.UpdateStatus(ClassStatus.Cancelled);

        // Assert
        Assert.AreEqual(ClassStatus.Cancelled, classSection.Status);
    }
}