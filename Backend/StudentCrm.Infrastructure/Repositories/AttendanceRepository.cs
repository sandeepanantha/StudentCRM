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

    public async Task<IEnumerable<AttendanceRecord>> GetAllAsync()
    {
        return await _context.AttendanceRecords.ToListAsync();
    }

    public async Task<AttendanceRecord?> GetByIdAsync(int id)
    {
        return await _context.AttendanceRecords.FindAsync(id);
    }

    public async Task<AttendanceRecord> AddAsync(AttendanceRecord attendance)
    {
        _context.AttendanceRecords.Add(attendance);
        await _context.SaveChangesAsync();
        return attendance;
    }

    public async Task<List<AttendanceRecord>> BulkAddAsync(IEnumerable<AttendanceRecord> attendances)
    {
        var records = attendances.ToList();
        _context.AttendanceRecords.AddRange(records);
        await _context.SaveChangesAsync();
        return records;
    }

    public async Task<AttendanceRecord> UpdateAsync(AttendanceRecord attendance)
    {
        _context.AttendanceRecords.Update(attendance);
        await _context.SaveChangesAsync();
        return attendance;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var attendance = await _context.AttendanceRecords.FindAsync(id);
        if (attendance is null)
            return false;

        _context.AttendanceRecords.Remove(attendance);
        await _context.SaveChangesAsync();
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