using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IGradeEntryRepository
{
    Task<IEnumerable<GradeEntry>> GetAllAsync();
    Task<GradeEntry?> GetByIdAsync(int id);
    Task<GradeEntry> AddAsync(GradeEntry gradeEntry);
    Task<List<GradeEntry>> BulkAddAsync(IEnumerable<GradeEntry> gradeEntries);
    Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<GradeEntry>> GetGradesForStudentAsync(Guid studentId, CancellationToken cancellationToken);
    Task<IEnumerable<GradeEntry>> GetGradesForClassSectionAsync(int classSectionId, CancellationToken cancellationToken);
    Task<IEnumerable<GradeEntry>> GetFinalGradesForStudentAsync(Guid studentId, int academicYearId, CancellationToken cancellationToken);
}