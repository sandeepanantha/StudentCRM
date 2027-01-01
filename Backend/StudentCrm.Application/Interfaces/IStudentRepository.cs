using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Student>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<Student> AddAsync(Student student, CancellationToken cancellationToken = default);
    Task<Student> UpdateAsync(Student student, CancellationToken cancellationToken = default);
    /// <summary>Optimistic update: throws ConcurrencyConflictException when the
    /// current version differs from <paramref name="expectedVersion"/>.</summary>
    Task<Student> UpdateAsync(Student student, long expectedVersion, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Student> PromoteStudentAsync(Guid studentId, int gradeLevelId, CancellationToken cancellationToken = default);
}
