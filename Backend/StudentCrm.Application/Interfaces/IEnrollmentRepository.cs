using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IEnrollmentRepository
{
    Task<IEnumerable<Enrollment>> GetActiveEnrollmentsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken);
    Task<Enrollment?> GetEnrollmentByStudentAndClassAsync(Guid studentId, int classSectionId);
    Task<IEnumerable<Enrollment>> GetEnrollmentsByClassAsync(int classSectionId);
    Task<Enrollment> AddAsync(Enrollment enrollment);
}