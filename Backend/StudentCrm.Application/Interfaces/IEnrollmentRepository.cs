using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IEnrollmentRepository
{
    Task<IEnumerable<Enrollment>> GetActiveEnrollmentsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken);
}