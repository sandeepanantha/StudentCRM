using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class GradeEntryRepository : IGradeEntryRepository
{
    private readonly AppDbContext _context;

    public GradeEntryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GradeEntry>> GetAllAsync()
    {
        return await _context.GradeEntries.ToListAsync();
    }

    public async Task<GradeEntry?> GetByIdAsync(int id)
    {
        return await _context.GradeEntries.FindAsync(id);
    }

    public async Task<GradeEntry> AddAsync(GradeEntry gradeEntry)
    {
        _context.GradeEntries.Add(gradeEntry);
        await _context.SaveChangesAsync();
        return gradeEntry;
    }

    public async Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry)
    {
        _context.GradeEntries.Update(gradeEntry);
        await _context.SaveChangesAsync();
        return gradeEntry;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var gradeEntry = await _context.GradeEntries.FindAsync(id);
        if (gradeEntry is null)
            return false;

        _context.GradeEntries.Remove(gradeEntry);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<GradeEntry>> GetGradesForStudentAsync(int studentId, CancellationToken cancellationToken)
    {
        return await _context.GradeEntries
            .Where(ge => ge.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<GradeEntry>> GetGradesForClassSectionAsync(int classSectionId, CancellationToken cancellationToken)
    {
        return await _context.GradeEntries
            .Where(ge => ge.ClassSectionId == classSectionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<GradeEntry>> GetFinalGradesForStudentAsync(int studentId, int academicYearId, CancellationToken cancellationToken)
    {
        // This would be implemented based on the specific requirements for final grades
        // For now, we'll return all grades for the student
        return await _context.GradeEntries
            .Where(ge => ge.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }
}