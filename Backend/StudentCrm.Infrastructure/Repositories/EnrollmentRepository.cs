using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _context;

    public EnrollmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Enrollment>> GetActiveEnrollmentsByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .Include(e => e.ClassSection)
            .Where(e => e.IsActive && e.ClassSection.AcademicYearId == academicYearId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Enrollment?> GetEnrollmentByStudentAndClassAsync(Guid studentId, int classSectionId)
    {
        return await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.ClassSectionId == classSectionId);
    }

    public async Task<IEnumerable<Enrollment>> GetEnrollmentsByClassAsync(int classSectionId)
    {
        return await _context.Enrollments
            .Where(e => e.ClassSectionId == classSectionId)
            .ToListAsync();
    }

    public async Task<Enrollment> AddAsync(Enrollment enrollment)
    {
        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        return enrollment;
    }
}