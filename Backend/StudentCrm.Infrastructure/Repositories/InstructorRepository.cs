using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Repositories;

public class InstructorRepository : IInstructorRepository
{
    private readonly AppDbContext _context;

    public InstructorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Instructor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Instructors.ToListAsync(cancellationToken);
    }

    public async Task<Instructor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Instructors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Instructor> AddAsync(Instructor instructor, CancellationToken cancellationToken = default)
    {
        _context.Instructors.Add(instructor);
        await _context.SaveChangesAsync(cancellationToken);
        return instructor;
    }

    public async Task<Instructor> UpdateAsync(Instructor instructor, CancellationToken cancellationToken = default)
        => await UpdateAsync(instructor, instructor.Version, cancellationToken);

    public async Task<Instructor> UpdateAsync(Instructor instructor, long expectedVersion, CancellationToken cancellationToken = default)
    {
        await VersionedUpdateHelper.SaveAsync(_context, instructor, expectedVersion,
            () => _context.Instructors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == instructor.Id, cancellationToken),
            nameof(Instructor), instructor.Id, cancellationToken);
        return instructor;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var instructor = await _context.Instructors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (instructor is null)
            return false;

        _context.Instructors.Remove(instructor);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}