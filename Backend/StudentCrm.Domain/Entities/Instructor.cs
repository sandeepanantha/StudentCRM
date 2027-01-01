using System.ComponentModel.DataAnnotations;

namespace StudentCrm.Domain.Entities;

public class Instructor : IMustHaveTenant, IVersionedEntity
{
    public string TenantId { get; set; } = string.Empty;
    public int Id { get; private set; }
    
    [Required]
    public string FirstName { get; private set; } = string.Empty;
    
    [Required]
    public string LastName { get; private set; } = string.Empty;
    
    public string? MiddleName { get; private set; }
    
    [Required]
    public string Email { get; private set; } = string.Empty;
    
    public string? PhoneNumber { get; private set; }
    
    public string? Department { get; private set; }
    /// <summary>Optimistic-concurrency token; starts at 1, increments on each successful update.</summary>
    public long Version { get; set; } = 1;
    
    private Instructor()
    {
        // For EF Core
    }
    
    public Instructor(string firstName, string lastName, string email, string? middleName = null, string? phoneNumber = null, string? department = null)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        MiddleName = middleName;
        PhoneNumber = phoneNumber;
        Department = department;
        
        Validate();
    }
    
    public void Update(string firstName, string lastName, string email, string? middleName, string? phoneNumber, string? department)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        MiddleName = middleName;
        PhoneNumber = phoneNumber;
        Department = department;
        
        Validate();
    }
    
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(FirstName));
        
        if (string.IsNullOrWhiteSpace(LastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(LastName));
        
        if (string.IsNullOrWhiteSpace(Email))
            throw new ArgumentException("Email cannot be null or empty", nameof(Email));
    }
}