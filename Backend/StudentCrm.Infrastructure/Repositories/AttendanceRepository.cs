using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _context;

    public AttendanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AttendanceRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AttendanceRecords.ToListAsync(cancellationToken);
    }

    public async Task<AttendanceRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.AttendanceRecords.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<AttendanceRecord> AddAsync(AttendanceRecord attendance, CancellationToken cancellationToken = default)
    {
        _context.AttendanceRecords.Add(attendance);
        await _context.SaveChangesAsync(cancellationToken);
        return attendance;
    }

    public async Task<List<AttendanceRecord>> BulkAddAsync(IEnumerable<AttendanceRecord> attendances, CancellationToken cancellationToken = default)
    {
        var records = attendances.ToList();
        _context.AttendanceRecords.AddRange(records);
        await _context.SaveChangesAsync(cancellationToken);
        return records;
    }

    public async Task<AttendanceRecord> UpdateAsync(AttendanceRecord attendance, CancellationToken cancellationToken = default)
    {
        _context.AttendanceRecords.Update(attendance);
        await _context.SaveChangesAsync(cancellationToken);
        return attendance;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var attendance = await _context.AttendanceRecords.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (attendance is null)
            return false;

        _context.AttendanceRecords.Remove(attendance);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<AttendanceRecord>> GetAttendanceForStudentAsync(Guid studentId, CancellationToken cancellationToken)
    {
        return await _context.AttendanceRecords
            .Where(ar => ar.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AttendanceRecord>> GetAttendanceForClassSectionAsync(int classSectionId, CancellationToken cancellationToken)
    {
        return await _context.AttendanceRecords
            .Where(ar => ar.ClassSectionId == classSectionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAsync(DateOnly date, CancellationToken cancellationToken)
    {
        return await _context.AttendanceRecords
            .Where(ar => ar.Date == date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AttendanceRecord>> GetAttendanceForDateAndClassSectionAsync(DateOnly date, int classSectionId, CancellationToken cancellationToken)
    {
        return await _context.AttendanceRecords
            .Where(ar => ar.Date == date && ar.ClassSectionId == classSectionId)
            .ToListAsync(cancellationToken);
    }
}