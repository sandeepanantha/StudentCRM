using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IEnrollmentRepository
{
    Task<IEnumerable<Enrollment>> GetActiveEnrollmentsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken = default);
    Task<Enrollment?> GetEnrollmentByStudentAndClassAsync(Guid studentId, int classSectionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Enrollment>> GetEnrollmentsByClassAsync(int classSectionId, CancellationToken cancellationToken = default);
    Task<Enrollment> AddAsync(Enrollment enrollment, CancellationToken cancellationToken = default);
}
