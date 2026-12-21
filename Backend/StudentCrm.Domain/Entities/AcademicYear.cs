using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

public class AcademicYear
{
    public int Id { get; private set; }
    
    [Required]
    public string Name { get; private set; } = string.Empty;
    
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    
    public bool IsActive { get; private set; }
    
    private AcademicYear()
    {
        // For EF Core
    }
    
    public AcademicYear(string name, DateOnly startDate, DateOnly endDate)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        StartDate = startDate;
        EndDate = endDate;
        
        Validate();
    }
    
    public void Update(string name, DateOnly startDate, DateOnly endDate, bool isActive)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        StartDate = startDate;
        EndDate = endDate;
        IsActive = isActive;
        
        Validate();
    }
    
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be null or empty", nameof(Name));
        
        if (StartDate >= EndDate)
            throw new ArgumentException("Start date must be before end date", nameof(StartDate));
    }
}