using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;
using StudentCrm.Infrastructure.Persistence;
using StudentCrm.Infrastructure.Repositories;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Infrastructure.Tests;

/// <summary>Two-admin lost-update scenario: both read v1; first save wins
/// (v2); second save with v1 must throw ConcurrencyConflictException and
/// leave the winner's data intact. Two AppDbContext instances share one
/// InMemory database, mirroring two HTTP requests.</summary>
[TestClass]
public class OptimisticConcurrencyTests
{
    private static (AppDbContext, AppDbContext) Pair()
    {
        var tenant = new TenantContext();
        tenant.SetTenant("test-tenant");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return (new AppDbContext(options, tenant), new AppDbContext(options, tenant));
    }

    [TestMethod]
    public async Task Student_StaleVersionUpdate_ThrowsAndPreservesWinner()
    {
        var (a, b) = Pair();
        var created = await new StudentRepository(a).AddAsync(new Student
        {
            FirstName = "Jane", LastName = "Doe", Email = "j@school.edu"
        });
        Assert.AreEqual(1L, created.Version);

        var aRead = await new StudentRepository(a).GetByIdAsync(created.Id);
        var bRead = await new StudentRepository(b).GetByIdAsync(created.Id);
        Assert.AreEqual(1L, aRead!.Version);
        Assert.AreEqual(1L, bRead!.Version);

        bRead.LastName = "Winner";
        var winner = await new StudentRepository(b).UpdateAsync(bRead, 1L);
        Assert.AreEqual(2L, winner.Version);

        aRead.LastName = "Loser";
        var ex = await Assert.ThrowsAsync<ConcurrencyConflictException>(
            () => new StudentRepository(a).UpdateAsync(aRead, 1L));
        Assert.AreEqual(1L, ex.ExpectedVersion);
        Assert.AreEqual(2L, ex.CurrentVersion);

        var stored = await new StudentRepository(b).GetByIdAsync(created.Id);
        Assert.AreEqual("Winner", stored!.LastName);
        Assert.AreEqual(2L, stored.Version);
        a.Dispose(); b.Dispose();
    }

    [TestMethod]
    public async Task Instructor_CurrentVersionUpdate_IncrementsVersion()
    {
        var (a, b) = Pair();
        var created = await new InstructorRepository(a).AddAsync(new Instructor("Ada", "Lovelace", "a@school.edu"));
        var read = await new InstructorRepository(b).GetByIdAsync(created.Id);
        read!.Update("Grace", "Hopper", "g@school.edu", null, null, "CS");
        var updated = await new InstructorRepository(b).UpdateAsync(read, 1L);
        Assert.AreEqual(2L, updated.Version);
        a.ChangeTracker.Clear(); // drop the tracked instance from AddAsync
        var stored = await new InstructorRepository(a).GetByIdAsync(created.Id);
        Assert.AreEqual("Grace", stored!.FirstName);
        Assert.AreEqual(2L, stored.Version);
        a.Dispose(); b.Dispose();
    }

    [TestMethod]
    public async Task GradeEntry_StaleVersionUpdate_Throws()
    {
        var (a, b) = Pair();
        var year = new AcademicYear("2024-2025", new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        a.AcademicYears.Add(year); a.SaveChanges();
        var level = new GradeLevel("Grade 1", 1);
        a.GradeLevels.Add(level); a.SaveChanges();
        var section = new ClassSection("Algebra", null, year.Id, level.Id, null,
            new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        a.ClassSections.Add(section); a.SaveChanges();

        var studentId = Guid.NewGuid();
        var created = await new GradeEntryRepository(a).AddAsync(new GradeEntry(
            studentId, section.Id, "Quiz 1", 80m, "B", new DateOnly(2024, 9, 10)));
        var bRead = await new GradeEntryRepository(b).GetByIdAsync(created.Id);
        bRead!.Update(studentId, section.Id, "Quiz 1", 95m, "A", new DateOnly(2024, 9, 10), null);
        await new GradeEntryRepository(b).UpdateAsync(bRead, 1L);

        var aRead = await new GradeEntryRepository(a).GetByIdAsync(created.Id);
        // aRead is freshly loaded (v2) in this context; emulate a stale client
        // holding v1 by writing with expectedVersion 1.
        var ex = await Assert.ThrowsAsync<ConcurrencyConflictException>(
            () => new GradeEntryRepository(a).UpdateAsync(aRead!, 1L));
        Assert.AreEqual(1L, ex.ExpectedVersion);
        Assert.AreEqual(2L, ex.CurrentVersion);
        var stored = await new GradeEntryRepository(b).GetByIdAsync(created.Id);
        Assert.AreEqual(95m, stored!.Score);
        a.Dispose(); b.Dispose();
    }
}
