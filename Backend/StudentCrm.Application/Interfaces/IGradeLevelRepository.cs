using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IGradeLevelRepository
{
    Task<GradeLevel?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<GradeLevel?> GetNextGradeLevelAsync(int currentGradeLevelNumber, CancellationToken cancellationToken);
}