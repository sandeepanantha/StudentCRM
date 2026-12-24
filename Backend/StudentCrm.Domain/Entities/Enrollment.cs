using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

public class Enrollment : IMustHaveTenant
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    
    [Required]
    public Guid StudentId { get; private set; }
    
    [Required]
    public int ClassSectionId { get; private set; }
    
    public DateOnly EnrollmentDate { get; private set; }
    public DateOnly? WithdrawalDate { get; private set; }
    
    public bool IsActive { get; private set; }
    
    // Navigation properties
    public ClassSection ClassSection { get; set; } = null!;
    
    private Enrollment()
    {
        // For EF Core
    }
    
    public Enrollment(Guid studentId, int classSectionId, DateOnly enrollmentDate)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        EnrollmentDate = enrollmentDate;
        IsActive = true;
        
        Validate();
    }
    
    public void Update(Guid studentId, int classSectionId, DateOnly enrollmentDate, DateOnly? withdrawalDate, bool isActive)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        EnrollmentDate = enrollmentDate;
        WithdrawalDate = withdrawalDate;
        IsActive = isActive;
        
        Validate();
    }
    
    public void Withdraw(DateOnly withdrawalDate)
    {
        WithdrawalDate = withdrawalDate;
        IsActive = false;
    }
    
    /// <summary>
    /// Determines if the enrollment is for a specific class section.
    /// </summary>
    /// <param name="classSectionId">The class section ID to check</param>
    /// <returns>True if the enrollment is for the specified class section</returns>
    public bool IsEnrolledInClass(int classSectionId) => ClassSectionId == classSectionId;
    
    private void Validate()
    {
        if (StudentId == Guid.Empty)
            throw new ArgumentException("Student ID is required", nameof(StudentId));
        
        if (ClassSectionId <= 0)
            throw new ArgumentException("Class section ID must be greater than zero", nameof(ClassSectionId));
        
        if (EnrollmentDate == DateOnly.MinValue)
            throw new ArgumentException("Enrollment date cannot be the default value", nameof(EnrollmentDate));
    }
}