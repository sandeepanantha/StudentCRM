namespace StudentCrm.Domain.Entities;

public class Student : IMustHaveTenant
{
    public string TenantId { get; set; } = string.Empty;
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public int? GradeLevelId { get; set; }
    public bool IsGraduated { get; set; } = false;
    
    public void PromoteToGradeLevel(int gradeLevelId)
    {
        GradeLevelId = gradeLevelId;
    }
    
    public void MarkAsGraduated()
    {
        IsGraduated = true;
    }
}
