using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IGradeEntryRepository
{
    Task<IEnumerable<GradeEntry>> GetAllAsync();
    Task<GradeEntry?> GetByIdAsync(int id);
    Task<GradeEntry> AddAsync(GradeEntry gradeEntry);
    Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<GradeEntry>> GetGradesForStudentAsync(int studentId, CancellationToken cancellationToken);
    Task<IEnumerable<GradeEntry>> GetGradesForClassSectionAsync(int classSectionId, CancellationToken cancellationToken);
    Task<IEnumerable<GradeEntry>> GetFinalGradesForStudentAsync(int studentId, int academicYearId, CancellationToken cancellationToken);
}