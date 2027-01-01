using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Application.Interfaces;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Students.ToListAsync(cancellationToken);
    }

    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Student> AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);
        return student;
    }

    public async Task<Student> UpdateAsync(Student student, CancellationToken cancellationToken = default)
        => await UpdateAsync(student, student.Version, cancellationToken);

    public async Task<Student> UpdateAsync(Student student, long expectedVersion, CancellationToken cancellationToken = default)
    {
        await VersionedUpdateHelper.SaveAsync(_context, student, expectedVersion,
            () => _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == student.Id, cancellationToken),
            nameof(Student), student.Id, cancellationToken);
        return student;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (student == null) return false;
        
        _context.Students.Remove(student);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Student> PromoteStudentAsync(Guid studentId, int gradeLevelId, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == studentId, cancellationToken);
        if (student == null) throw new ArgumentException("Student not found", nameof(studentId));
        
        student.PromoteToGradeLevel(gradeLevelId);
        await VersionedUpdateHelper.SaveAsync(_context, student, student.Version,
            () => _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == studentId, cancellationToken),
            nameof(Student), studentId, cancellationToken);
        return student;
    }
}