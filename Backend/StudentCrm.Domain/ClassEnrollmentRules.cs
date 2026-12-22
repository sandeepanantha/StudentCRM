using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain;

/// <summary>
/// Provides business rules for class enrollment.
/// </summary>
public static class ClassEnrollmentRules
{
    /// <summary>
    /// Validates if a student can be enrolled in a class section based on business rules.
    /// </summary>
    /// <param name="classSection">The class section to enroll in.</param>
    /// <param name="studentId">The ID of the student to enroll.</param>
    /// <param name="enrollmentDate">The date of enrollment.</param>
    /// <param name="currentEnrollmentCount">The current number of active enrollments in the class section.</param>
    /// <returns>A Result indicating success or failure with an error message if applicable.</returns>
    public static Result ValidateEnrollment(ClassSection classSection, Guid studentId, DateOnly enrollmentDate, int currentEnrollmentCount = 0)
    {
        if (studentId == Guid.Empty)
        {
            return Result.Failure("Cannot enroll - student ID is required.");
        }

        // Enrollment must fall within the class session dates.
        if (!classSection.IsValidSessionDate(enrollmentDate))
        {
            return Result.Failure("Cannot enroll - enrollment date is outside the class session dates.");
        }

        // Prevent enrolling a student if the class has reached MaxCapacity
        if (classSection.MaxCapacity > 0 && currentEnrollmentCount >= classSection.MaxCapacity)
        {
            return Result.Failure("Cannot enroll - class has reached maximum capacity.");
        }

        // Prevent enrollment if the class status is Archived or Cancelled
        if (classSection.Status == ClassStatus.Archived)
        {
            return Result.Failure("Cannot enroll in an archived class.");
        }

        if (classSection.Status == ClassStatus.Cancelled)
        {
            return Result.Failure("Cannot enroll in a cancelled class.");
        }

        // Return success if all validation rules pass
        return Result.Success();
    }

    /// <summary>
    /// Creates a new enrollment for a student in a class section.
    /// </summary>
    /// <param name="studentId">The ID of the student to enroll.</param>
    /// <param name="classSection">The class section to enroll in.</param>
    /// <param name="enrollmentDate">The date of enrollment.</param>
    /// <returns>A Result containing the new enrollment if successful, or an error message if not.</returns>
    public static Result<Enrollment> CreateEnrollment(Guid studentId, ClassSection classSection, DateOnly enrollmentDate, int currentEnrollmentCount = 0)
    {
        // First validate the enrollment rules
        var validation = ValidateEnrollment(classSection, studentId, enrollmentDate, currentEnrollmentCount);
        if (!validation.IsSuccess)
        {
            return Result<Enrollment>.Failure(validation.Error!);
        }

        // Create the enrollment
        var enrollment = new Enrollment(studentId, classSection.Id, enrollmentDate);
        return Result<Enrollment>.Success(enrollment);
    }
}