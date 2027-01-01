using System.ComponentModel.DataAnnotations;
using StudentCrm.Domain;

namespace StudentCrm.Domain.Entities;

public class ClassSection : IMustHaveTenant
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    
    [Required]
    public string Name { get; private set; } = string.Empty;
    
    public string? Description { get; private set; }
    
    [Required]
    public int AcademicYearId { get; private set; }
    
    [Required]
    public int GradeLevelId { get; private set; }
    
    public int? InstructorId { get; private set; }
    
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    public ClassStatus Status { get; private set; } = ClassStatus.Active;
    public bool IsActive { get; private set; }
    public int MaxCapacity { get; set; } = 0;
    /// <summary>Active enrollments; invariant: MaxCapacity == 0 (unlimited) or EnrolledCount &lt;= MaxCapacity.</summary>
    public int EnrolledCount { get; set; }
    /// <summary>PostgreSQL system column used for EF Core optimistic concurrency (xmin).</summary>
    public uint xmin { get; set; }
    
    // Navigation properties
    public AcademicYear AcademicYear { get; set; } = null!;
    public GradeLevel GradeLevel { get; set; } = null!;
    public Instructor? Instructor { get; set; }
    
    private ClassSection()
    {
        // For EF Core
    }
    
    public ClassSection(string name, string? description, int academicYearId, int gradeLevelId, int? instructorId, DateOnly startDate, DateOnly endDate)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        AcademicYearId = academicYearId;
        GradeLevelId = gradeLevelId;
        InstructorId = instructorId;
        StartDate = startDate;
        EndDate = endDate;
        
        Validate();
    }
    
    public void Update(string name, string? description, int academicYearId, int gradeLevelId, int? instructorId, DateOnly startDate, DateOnly endDate, bool isActive)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        AcademicYearId = academicYearId;
        GradeLevelId = gradeLevelId;
        InstructorId = instructorId;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = isActive;
        
        Validate();
    }

    /// <summary>Atomically claims one seat. Throws <see cref="StudentCrm.Domain.Exceptions.CapacityExceededException"/> when full.</summary>
    public void IncrementEnrolledCount()
    {
        if (MaxCapacity > 0 && EnrolledCount >= MaxCapacity)
            throw new StudentCrm.Domain.Exceptions.CapacityExceededException(
                "Class has reached maximum capacity.");
        EnrolledCount++;
    }

    public void AssignInstructor(int instructorId)
    {
        InstructorId = instructorId;
    }
    
    private void Validate() 
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be null or empty", nameof(Name));
        
        if (StartDate >= EndDate)
            throw new ArgumentException("Start date must be before end date", nameof(StartDate));
    }

    /// <summary>Checks if a date is valid for this class session (within start and end dates).</summary>
    /// <param name="date">The date to validate</param>
    /// <returns>True if the date is within the class session dates</returns>
    public bool IsValidSessionDate(DateOnly date) => date >= StartDate && date <= EndDate;

    public void UpdateStatus(ClassStatus status)
    {
        Status = status;
    }
}