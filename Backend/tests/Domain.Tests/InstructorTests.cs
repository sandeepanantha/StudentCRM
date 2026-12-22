using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class InstructorTests
{
    [TestMethod]
    public void Constructor_WithValidParameters_ShouldCreateInstructor()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        var middleName = "Michael";
        var phoneNumber = "123-456-7890";
        var department = "Mathematics";

        // Act
        var instructor = new Instructor(firstName, lastName, email, middleName, phoneNumber, department);

        // Assert
        Assert.AreEqual(firstName, instructor.FirstName);
        Assert.AreEqual(lastName, instructor.LastName);
        Assert.AreEqual(email, instructor.Email);
        Assert.AreEqual(middleName, instructor.MiddleName);
        Assert.AreEqual(phoneNumber, instructor.PhoneNumber);
        Assert.AreEqual(department, instructor.Department);
    }

    [TestMethod]
    public void Constructor_WithNullFirstName_ShouldThrowArgumentNullException()
    {
        // Arrange
        string firstName = null!;
        var lastName = "Doe";
        var email = "john.doe@example.com";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Constructor_WithEmptyFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var firstName = "";
        var lastName = "Doe";
        var email = "john.doe@example.com";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Constructor_WithNullLastName_ShouldThrowArgumentNullException()
    {
        // Arrange
        var firstName = "John";
        string lastName = null!;
        var email = "john.doe@example.com";

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Constructor_WithEmptyLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var firstName = "John";
        var lastName = "";
        var email = "john.doe@example.com";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Constructor_WithNullEmail_ShouldThrowArgumentNullException()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        string email = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Constructor_WithEmptyEmail_ShouldThrowArgumentException()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Instructor(firstName, lastName, email));
    }

    [TestMethod]
    public void Update_WithValidParameters_ShouldUpdateInstructor()
    {
        // Arrange
        var instructor = new Instructor("John", "Doe", "john.doe@example.com");
        
        var newFirstName = "Jane";
        var newLastName = "Smith";
        var newEmail = "jane.smith@example.com";
        var newMiddleName = "Elizabeth";
        var newPhoneNumber = "098-765-4321";
        var newDepartment = "Science";

        // Act
        instructor.Update(newFirstName, newLastName, newEmail, newMiddleName, newPhoneNumber, newDepartment);

        // Assert
        Assert.AreEqual(newFirstName, instructor.FirstName);
        Assert.AreEqual(newLastName, instructor.LastName);
        Assert.AreEqual(newEmail, instructor.Email);
        Assert.AreEqual(newMiddleName, instructor.MiddleName);
        Assert.AreEqual(newPhoneNumber, instructor.PhoneNumber);
        Assert.AreEqual(newDepartment, instructor.Department);
    }
}