using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

public class GradeLevel
{
    public int Id { get; private set; }
    
    [Required]
    public string Name { get; private set; } = string.Empty;
    
    public int GradeLevelNumber { get; private set; }
    
    public string? Description { get; private set; }
    
    private GradeLevel()
    {
        // For EF Core
    }
    
    public GradeLevel(string name, int gradeLevelNumber, string? description = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        GradeLevelNumber = gradeLevelNumber;
        Description = description;
        
        Validate();
    }
    
    public void Update(string name, int gradeLevelNumber, string? description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        GradeLevelNumber = gradeLevelNumber;
        Description = description;
        
        Validate();
    }
    
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be null or empty", nameof(Name));
        
        if (GradeLevelNumber < 0)
            throw new ArgumentException("Grade level number cannot be negative", nameof(GradeLevelNumber));
    }
}