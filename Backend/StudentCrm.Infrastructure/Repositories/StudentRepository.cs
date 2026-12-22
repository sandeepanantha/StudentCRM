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

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _context.Students.ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(Guid id)
    {
        return await _context.Students.FindAsync(id);
    }

    public async Task<Student> AddAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student> UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return false;
        
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Student> PromoteStudentAsync(Guid studentId, int gradeLevelId)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student == null) throw new ArgumentException("Student not found", nameof(studentId));
        
        student.PromoteToGradeLevel(gradeLevelId);
        await _context.SaveChangesAsync();
        return student;
    }
}