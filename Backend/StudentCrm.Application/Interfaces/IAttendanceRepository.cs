using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IAttendanceRepository
{
    Task<IEnumerable<AttendanceRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AttendanceRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AttendanceRecord> AddAsync(AttendanceRecord attendance, CancellationToken cancellationToken = default);
    Task<List<AttendanceRecord>> BulkAddAsync(IEnumerable<AttendanceRecord> attendances, CancellationToken cancellationToken = default);
    Task<AttendanceRecord> UpdateAsync(AttendanceRecord attendance, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForStudentAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForClassSectionAsync(int classSectionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAndClassSectionAsync(DateOnly date, int classSectionId, CancellationToken cancellationToken = default);
}
