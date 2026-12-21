using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IInstructorRepository
{
    Task<IEnumerable<Instructor>> GetAllAsync();
    Task<Instructor?> GetByIdAsync(int id);
    Task<Instructor> AddAsync(Instructor instructor);
    Task<Instructor> UpdateAsync(Instructor instructor);
    Task<bool> DeleteAsync(int id);
}