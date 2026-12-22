using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IClassSectionRepository
{
    Task<IEnumerable<ClassSection>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClassSection?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClassSection> AddAsync(ClassSection classSection, CancellationToken cancellationToken = default);
    Task<ClassSection> UpdateAsync(ClassSection classSection, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ClassSection>> GetClassSectionsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken = default);
}
