using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IInstructorRepository
{
    Task<IEnumerable<Instructor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Instructor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Instructor> AddAsync(Instructor instructor, CancellationToken cancellationToken = default);
    Task<Instructor> UpdateAsync(Instructor instructor, CancellationToken cancellationToken = default);
    /// <summary>Optimistic update: throws ConcurrencyConflictException when the
    /// current version differs from <paramref name="expectedVersion"/>.</summary>
    Task<Instructor> UpdateAsync(Instructor instructor, long expectedVersion, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
