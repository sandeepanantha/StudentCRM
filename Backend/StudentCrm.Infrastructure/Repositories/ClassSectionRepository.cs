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

    public async Task<IEnumerable<ClassSection>> GetAllAsync()
    {
        return await _context.ClassSections.ToListAsync();
    }

    public async Task<ClassSection?> GetByIdAsync(int id)
    {
        return await _context.ClassSections.FindAsync(id);
    }

    public async Task<ClassSection> AddAsync(ClassSection classSection)
    {
        _context.ClassSections.Add(classSection);
        await _context.SaveChangesAsync();
        return classSection;
    }

    public async Task<ClassSection> UpdateAsync(ClassSection classSection)
    {
        _context.ClassSections.Update(classSection);
        await _context.SaveChangesAsync();
        return classSection;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var classSection = await _context.ClassSections.FindAsync(id);
        if (classSection is null)
            return false;

        _context.ClassSections.Remove(classSection);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ClassSection>> GetClassSectionsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken)
    {
        return await _context.ClassSections
            .Where(cs => cs.AcademicYearId == academicYearId)
            .ToListAsync(cancellationToken);
    }
}