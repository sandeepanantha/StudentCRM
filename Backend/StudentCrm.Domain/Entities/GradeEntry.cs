using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

public class GradeEntry : IMustHaveTenant, IVersionedEntity
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    
    [Required]
    public Guid StudentId { get; private set; }
    
    [Required]
    public int ClassSectionId { get; private set; }
    
    [Required]
    public string AssignmentName { get; private set; } = string.Empty;
    
    public decimal? Score { get; private set; }
    public string? LetterGrade { get; private set; }
    public DateOnly Date { get; private set; }
    public string? Notes { get; private set; }
    /// <summary>Optimistic-concurrency token; starts at 1, increments on each successful update.</summary>
    public long Version { get; set; } = 1;
    
    // Navigation properties
    public ClassSection ClassSection { get; set; } = null!;
    
    private GradeEntry()
    {
        // For EF Core
    }
    
    public GradeEntry(Guid studentId, int classSectionId, string assignmentName, decimal? score, string? letterGrade, DateOnly date, string? notes = null)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        AssignmentName = assignmentName ?? throw new ArgumentNullException(nameof(assignmentName));
        Score = score;
        LetterGrade = letterGrade;
        Date = date;
        Notes = notes;
        
        Validate();
    }
    
    public void Update(Guid studentId, int classSectionId, string assignmentName, decimal? score, string? letterGrade, DateOnly date, string? notes)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        AssignmentName = assignmentName ?? throw new ArgumentNullException(nameof(assignmentName));
        Score = score;
        LetterGrade = letterGrade;
        Date = date;
        Notes = notes;
        
        Validate();
    }
    
    private void Validate()
    {
        if (StudentId == Guid.Empty)
            throw new ArgumentException("Student ID is required", nameof(StudentId));
        
        if (ClassSectionId <= 0)
            throw new ArgumentException("Class section ID must be greater than zero", nameof(ClassSectionId));
        
        if (string.IsNullOrWhiteSpace(AssignmentName))
            throw new ArgumentException("Assignment name cannot be null or empty", nameof(AssignmentName));
        
        if (Date == DateOnly.MinValue)
            throw new ArgumentException("Date cannot be the default value", nameof(Date));
    }
}