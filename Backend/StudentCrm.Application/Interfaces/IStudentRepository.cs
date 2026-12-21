using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(Guid id);
    Task<Student> AddAsync(Student student);
    Task<Student> UpdateAsync(Student student);
    Task<bool> DeleteAsync(Guid id);
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Student> PromoteStudentAsync(int studentId, int gradeLevelId);
}