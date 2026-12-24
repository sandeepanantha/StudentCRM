using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentCrm.Domain.Entities;

/// <summary>
/// Represents an attendance record for a student in a specific class session.
/// </summary>
public class AttendanceRecord : IMustHaveTenant
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    
    [Required]
    public Guid StudentId { get; private set; }
    
    [Required]
    public int ClassSectionId { get; private set; }
    
    [Required]
    public DateOnly Date { get; private set; }
    
    public AttendanceType Type { get; private set; }
    
    public string? Notes { get; private set; }
    
    // Navigation properties
    public ClassSection ClassSection { get; set; } = null!;
    
    private AttendanceRecord()
    {
        // For EF Core
    }
    
    public AttendanceRecord(Guid studentId, int classSectionId, DateOnly date, AttendanceType type, string? notes = null)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        Date = date;
        Type = type;
        Notes = notes;
        
        Validate();
    }
    
    public void Update(Guid studentId, int classSectionId, DateOnly date, AttendanceType type, string? notes)
    {
        StudentId = studentId;
        ClassSectionId = classSectionId;
        Date = date;
        Type = type;
        Notes = notes;
        
        Validate();
    }
    
    private void Validate()
    {
        if (StudentId == Guid.Empty)
            throw new ArgumentException("Student ID is required", nameof(StudentId));
        
        if (ClassSectionId <= 0)
            throw new ArgumentException("Class section ID must be greater than zero", nameof(ClassSectionId));
        
        if (Date == DateOnly.MinValue)
            throw new ArgumentException("Date cannot be the default value", nameof(Date));
        
        if (!Enum.IsDefined(typeof(AttendanceType), Type))
            throw new ArgumentException("Invalid attendance type specified", nameof(Type));
    }
}