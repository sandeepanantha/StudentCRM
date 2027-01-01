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

    public async Task<IEnumerable<GradeEntry>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.GradeEntries.ToListAsync(cancellationToken);
    }

    public async Task<GradeEntry?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.GradeEntries.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<GradeEntry> AddAsync(GradeEntry gradeEntry, CancellationToken cancellationToken = default)
    {
        _context.GradeEntries.Add(gradeEntry);
        await _context.SaveChangesAsync(cancellationToken);
        return gradeEntry;
    }

    public async Task<List<GradeEntry>> BulkAddAsync(IEnumerable<GradeEntry> gradeEntries, CancellationToken cancellationToken = default)
    {
        var entries = gradeEntries.ToList();
        _context.GradeEntries.AddRange(entries);
        await _context.SaveChangesAsync(cancellationToken);
        return entries;
    }

    public async Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry, CancellationToken cancellationToken = default)
        => await UpdateAsync(gradeEntry, gradeEntry.Version, cancellationToken);

    public async Task<GradeEntry> UpdateAsync(GradeEntry gradeEntry, long expectedVersion, CancellationToken cancellationToken = default)
    {
        await VersionedUpdateHelper.SaveAsync(_context, gradeEntry, expectedVersion,
            () => _context.GradeEntries.AsNoTracking().FirstOrDefaultAsync(x => x.Id == gradeEntry.Id, cancellationToken),
            nameof(GradeEntry), gradeEntry.Id, cancellationToken);
        return gradeEntry;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var gradeEntry = await _context.GradeEntries.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (gradeEntry is null)
            return false;

        _context.GradeEntries.Remove(gradeEntry);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<GradeEntry>> GetGradesForStudentAsync(Guid studentId, CancellationToken cancellationToken)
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

    public async Task<IEnumerable<GradeEntry>> GetFinalGradesForStudentAsync(Guid studentId, int academicYearId, CancellationToken cancellationToken)
    {
        // Final grades = every grade recorded for the student in class sections
        // that belong to the given academic year.
        return await _context.GradeEntries
            .Include(g => g.ClassSection)
            .Where(g => g.StudentId == studentId && g.ClassSection.AcademicYearId == academicYearId)
            .ToListAsync(cancellationToken);
    }
}