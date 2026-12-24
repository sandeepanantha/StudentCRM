using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class ClassSectionRepository : IClassSectionRepository
{
    private readonly AppDbContext _context;

    public ClassSectionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClassSection>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ClassSections.ToListAsync(cancellationToken);
    }

    public async Task<ClassSection?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ClassSections.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<ClassSection> AddAsync(ClassSection classSection, CancellationToken cancellationToken = default)
    {
        _context.ClassSections.Add(classSection);
        await _context.SaveChangesAsync(cancellationToken);
        return classSection;
    }

    public async Task<ClassSection> UpdateAsync(ClassSection classSection, CancellationToken cancellationToken = default)
    {
        _context.ClassSections.Update(classSection);
        await _context.SaveChangesAsync(cancellationToken);
        return classSection;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var classSection = await _context.ClassSections.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (classSection is null)
            return false;

        _context.ClassSections.Remove(classSection);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<ClassSection>> GetClassSectionsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken)
    {
        return await _context.ClassSections
            .Where(cs => cs.AcademicYearId == academicYearId)
            .ToListAsync(cancellationToken);
    }
}