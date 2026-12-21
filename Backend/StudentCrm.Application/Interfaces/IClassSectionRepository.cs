using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IClassSectionRepository
{
    Task<IEnumerable<ClassSection>> GetAllAsync();
    Task<ClassSection?> GetByIdAsync(int id);
    Task<ClassSection> AddAsync(ClassSection classSection);
    Task<ClassSection> UpdateAsync(ClassSection classSection);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ClassSection>> GetClassSectionsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken);
}