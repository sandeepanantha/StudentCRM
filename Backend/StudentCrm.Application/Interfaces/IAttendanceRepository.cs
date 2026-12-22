using StudentCrm.Domain.Entities;

namespace StudentCrm.Application.Interfaces;

public interface IAttendanceRepository
{
    Task<IEnumerable<AttendanceRecord>> GetAllAsync();
    Task<AttendanceRecord?> GetByIdAsync(int id);
    Task<AttendanceRecord> AddAsync(AttendanceRecord attendance);
    Task<List<AttendanceRecord>> BulkAddAsync(IEnumerable<AttendanceRecord> attendances);
    Task<AttendanceRecord> UpdateAsync(AttendanceRecord attendance);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForStudentAsync(Guid studentId, CancellationToken cancellationToken);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForClassSectionAsync(int classSectionId, CancellationToken cancellationToken);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAsync(DateOnly date, CancellationToken cancellationToken);
    Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAndClassSectionAsync(DateOnly date, int classSectionId, CancellationToken cancellationToken);
}