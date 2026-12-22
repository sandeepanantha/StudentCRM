using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(Guid id);
    Task<Student> AddAsync(Student student);
    Task<Student> UpdateAsync(Student student);
    Task<bool> DeleteAsync(Guid id);
    Task<Student> PromoteStudentAsync(Guid studentId, int gradeLevelId);
}