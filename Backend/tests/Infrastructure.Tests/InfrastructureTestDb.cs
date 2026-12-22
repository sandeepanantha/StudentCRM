using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Tests;

/// <summary>
/// Provides a fresh EF Core in-memory database per test, so each test runs
/// against an isolated store with no external dependencies.
///
/// Note: the InMemory provider keeps data in memory and does NOT enforce
/// relational constraints (unique indexes / foreign keys) or perform real
/// SQL joins the way the Npgsql/PostgreSQL provider used in production does.
/// Model-level configuration (indexes, relationships, delete behaviors) is
/// still exercised by the metadata tests in AppDbContextTests.
/// </summary>
public sealed class InfrastructureTestDb : IDisposable
{
    private readonly string _databaseName;

    public AppDbContext Context { get; }

    public InfrastructureTestDb()
    {
        // A unique database name per test instance guarantees isolation:
        // the in-memory store is keyed by name, so tests never see each other's data.
        _databaseName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .Options;

        Context = new AppDbContext(options);
    }

    public AcademicYear SeedAcademicYear(string name = "2024-2025")
    {
        var year = new AcademicYear(name, new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        Context.AcademicYears.Add(year);
        Context.SaveChanges();
        return year;
    }

    public GradeLevel SeedGradeLevel(int number = 9)
    {
        var level = new GradeLevel($"Grade {number}", number);
        Context.GradeLevels.Add(level);
        Context.SaveChanges();
        return level;
    }

    public Instructor SeedInstructor(string email = "teacher@school.edu")
    {
        var instructor = new Instructor("Ada", "Lovelace", email);
        Context.Instructors.Add(instructor);
        Context.SaveChanges();
        return instructor;
    }

    public ClassSection SeedClassSection(
        AcademicYear? year = null,
        GradeLevel? level = null,
        int? instructorId = null,
        string name = "Algebra I")
    {
        year ??= SeedAcademicYear();
        level ??= SeedGradeLevel();

        var section = new ClassSection(
            name,
            null,
            year.Id,
            level.Id,
            instructorId,
            new DateOnly(2024, 9, 1),
            new DateOnly(2025, 6, 30));

        Context.ClassSections.Add(section);
        Context.SaveChanges();
        return section;
    }

    public void Dispose()
    {
        Context.Dispose();
    }
}