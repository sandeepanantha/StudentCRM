using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Infrastructure.Tests;

public class InfrastructureTestDb : IDisposable
{
    public AppDbContext Context { get; }

    public InfrastructureTestDb()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant("test-tenant");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        Context = new AppDbContext(options, tenantContext);
    }

    public AcademicYear SeedAcademicYear(string name = "2024-2025")
    {
        var year = new AcademicYear(name, new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        Context.AcademicYears.Add(year);
        Context.SaveChanges();
        return year;
    }

    public GradeLevel SeedGradeLevel(int gradeLevelNumber = 1)
    {
        var level = new GradeLevel($"Grade {gradeLevelNumber}", gradeLevelNumber);
        Context.GradeLevels.Add(level);
        Context.SaveChanges();
        return level;
    }

    public ClassSection SeedClassSection(string name = "Algebra I")
    {
        var year = SeedAcademicYear();
        var level = SeedGradeLevel();
        var section = new ClassSection(name, null, year.Id, level.Id, null,
            new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        Context.ClassSections.Add(section);
        Context.SaveChanges();
        return section;
    }

    public void Dispose() => Context.Dispose();
}
