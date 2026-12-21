using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain;

/// <summary>
/// Provides business logic for class enrollments.
/// </summary>
public class EnrollmentService
{
    /// <summary>
    /// Enrolls a student in a class section, applying business rules.
    /// </summary>
    /// <param name="studentId">The ID of the student to enroll.</param>
    /// <param name="classSection">The class section to enroll in.</param>
    /// <param name="enrollmentDate">The date of enrollment.</param>
    /// <returns>A Result indicating success or failure with an error message if applicable.</returns>
    public Result EnrollStudent(int studentId, ClassSection classSection, DateOnly enrollmentDate)
    {
        // Check if class is archived or cancelled
        if (classSection.Status == ClassStatus.Archived || classSection.Status == ClassStatus.Cancelled)
        {
            return Result.Failure("Cannot enroll in an archived or cancelled class.");
        }

        // Check if class has reached maximum capacity
        // Note: This would require a method to count current enrollments, which would typically be implemented in a repository
        // For now, we'll assume there's a way to check this
        if (classSection.MaxCapacity > 0 && GetEnrollmentCount(classSection.Id) >= classSection.MaxCapacity)
        {
            return Result.Failure("Cannot enroll - class has reached maximum capacity.");
        }

        // Check for duplicate active enrollments
        if (HasActiveEnrollment(studentId, classSection.Id))
        {
            return Result.Failure("Student is already enrolled in this class.");
        }

        // If all checks pass, enrollment is valid
        return Result.Success();
    }

    /// <summary>
    /// Gets the count of active enrollments for a class section.
    /// </summary>
    /// <param name="classSectionId">The ID of the class section.</param>
    /// <returns>The number of active enrollments.</returns>
    private int GetEnrollmentCount(int classSectionId)
    {
        // This would be implemented with a repository in a real application
        // For now, returning 0 to avoid compilation error
        return 0;
    }

    /// <summary>
    /// Checks if a student has an active enrollment in a class section.
    /// </summary>
    /// <param name="studentId">The ID of the student.</param>
    /// <param name="classSectionId">The ID of the class section.</param>
    /// <returns>True if the student has an active enrollment, false otherwise.</returns>
    private bool HasActiveEnrollment(int studentId, int classSectionId)
    {
        // This would be implemented with a repository in a real application
        // For now, returning false to avoid compilation error
        return false;
    }
}