using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IGradeEntryRepository
{
    Task<IEnumerable<GradeEntry>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GradeEntry?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GradeEntry> AddAsync(GradeEntry gradeEntry, CancellationToken cancellationToken = default);
    Task<List<GradeEntry>> BulkAddAsync(IEnumerable<GradeEntry> gradeEntries, CancellationToken cancellationToken = default);
    Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry, CancellationToken cancellationToken = default);
    /// <summary>Optimistic update: throws ConcurrencyConflictException when the
    /// current version differs from <paramref name="expectedVersion"/>.</summary>
    Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry, long expectedVersion, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GradeEntry>> GetGradesForStudentAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<GradeEntry>> GetGradesForClassSectionAsync(int classSectionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<GradeEntry>> GetFinalGradesForStudentAsync(Guid studentId, int academicYearId, CancellationToken cancellationToken = default);
}
