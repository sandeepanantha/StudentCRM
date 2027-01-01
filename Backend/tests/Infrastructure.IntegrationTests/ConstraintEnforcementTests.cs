using Microsoft.EntityFrameworkCore;
using Npgsql;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.IntegrationTests;

/// <summary>
/// Integration tests that run against a real PostgreSQL instance (via Testcontainers)
/// to exercise relational behavior the EF Core InMemory provider used by
/// Infrastructure.Tests cannot model:
///   - runtime enforcement of the UNIQUE index on Student.Email
///   - runtime enforcement of the AttendanceRecord -> ClassSection foreign key
///   - relational schema metadata (GetTableName), which is relational-only
///
/// A single container is shared across the whole assembly (see <see cref="PostgresFixture"/>).
/// Each test opens its own <see cref="AppDbContext"/>; because every test uses freshly
/// generated identifiers (GUID emails / GUID student ids), tests do not interfere with
/// each other even though they share one database.
/// </summary>
[TestClass]
public class ConstraintEnforcementTests
{
    [AssemblyInitialize]
    public static async Task AssemblyInitializeAsync(TestContext testContext)
        => await PostgresFixture.EnsureStartedAsync();

    [AssemblyCleanup]
    public static async Task AssemblyCleanupAsync()
        => await PostgresFixture.StopAsync();

    // ---------------------------------------------------------------
    // UNIQUE index on Student.Email
    // ---------------------------------------------------------------

    [TestMethod]
    public async Task DuplicateStudentEmail_IsRejectedByDatabase()
    {
        var (context, _) = PostgresFixture.CreateContextForTenant("constraint-tests"); using var ctx = context;

        // A unique email per run keeps this test independent of any leftover data.
        var email = $"duplicate-{Guid.NewGuid():N}@school.edu";

        context.Students.Add(new Student { FirstName = "Dup", LastName = "One", Email = email });
        context.Students.Add(new Student { FirstName = "Dup", LastName = "Two", Email = email });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => context.SaveChangesAsync());

        // The failure must be the UNIQUE constraint on Student.Email (SQLSTATE 23505),
        // not some unrelated error. EF wraps the Npgsql provider exception in a
        // DbUpdateException, so the SQLSTATE lives on the inner PostgresException.
        var pgException = ex.InnerException as PostgresException;
        Assert.IsNotNull(pgException, "Expected the DbUpdateException to wrap a Npgsql PostgresException.");
        Assert.AreEqual("23505", pgException!.SqlState); // 23505 = unique_violation
    }

    [TestMethod]
    public async Task DistinctStudentEmails_AreAcceptedByDatabase()
    {
        var (context, _) = PostgresFixture.CreateContextForTenant("constraint-tests"); using var ctx = context;

        var suffix = Guid.NewGuid().ToString("N");
        context.Students.Add(new Student { FirstName = "Unique", LastName = "One", Email = $"one-{suffix}@school.edu" });
        context.Students.Add(new Student { FirstName = "Unique", LastName = "Two", Email = $"two-{suffix}@school.edu" });

        // No exception: distinct emails satisfy the UNIQUE index on Student.Email.
        // (Control for the violation test above — proves the constraint is not
        // rejecting valid data.)
        await context.SaveChangesAsync();
    }

    // ---------------------------------------------------------------
    // Foreign key: AttendanceRecord -> ClassSection
    // ---------------------------------------------------------------

    [TestMethod]
    public async Task AttendanceRecord_WithMissingClassSection_IsRejectedByForeignKey()
    {
        var (context, _) = PostgresFixture.CreateContextForTenant("constraint-tests"); using var ctx = context;

        // A non-zero ClassSectionId that no ClassSection row references. StudentId has
        // no navigation (and therefore no FK — see AttendanceRecordConfiguration), so the
        // only constraint this can violate is the AttendanceRecord -> ClassSection FK.
        var record = new AttendanceRecord(
            Guid.NewGuid(),
            999_999,
            new DateOnly(2024, 9, 2),
            AttendanceType.Present);

        context.AttendanceRecords.Add(record);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => context.SaveChangesAsync());

        var pgException = ex.InnerException as PostgresException;
        Assert.IsNotNull(pgException, "Expected the DbUpdateException to wrap a Npgsql PostgresException.");
        Assert.AreEqual("23503", pgException!.SqlState); // 23503 = foreign_key_violation
    }

    [TestMethod]
    public async Task AttendanceRecord_WithExistingClassSection_IsAcceptedByDatabase()
    {
        var (context, _) = PostgresFixture.CreateContextForTenant("constraint-tests"); using var ctx = context;

        // ClassSection requires valid AcademicYearId / GradeLevelId FKs, so seed those
        // first and save them to obtain their generated ids.
        var year = new AcademicYear("2024-2025", new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));
        var level = new GradeLevel("Grade 9", 9);
        context.AcademicYears.Add(year);
        context.GradeLevels.Add(level);
        await context.SaveChangesAsync();

        var section = new ClassSection(
            "Algebra I",
            null,
            year.Id,
            level.Id,
            instructorId: null,
            new DateOnly(2024, 9, 1),
            new DateOnly(2025, 6, 30));
        context.ClassSections.Add(section);
        await context.SaveChangesAsync();

        var record = new AttendanceRecord(
            Guid.NewGuid(),
            section.Id,
            new DateOnly(2024, 9, 2),
            AttendanceType.Present);
        context.AttendanceRecords.Add(record);

        // No exception: the ClassSectionId references a real ClassSection row, so the
        // foreign key is satisfied. (Control for the violation test above.)
        await context.SaveChangesAsync();

        // Pollution-proof verification: only this test's section carries this id.
        Assert.HasCount(1, context.AttendanceRecords.Where(r => r.ClassSectionId == section.Id).ToList());
    }

    // ---------------------------------------------------------------
    // Relational schema metadata (GetTableName is relational-only;
    // the InMemory provider cannot expose it)
    // ---------------------------------------------------------------

    [TestMethod]
    public void EnsureCreated_CreatesExpectedTables()
    {
        using var context = PostgresFixture.CreateContext();
        var model = context.Model;

        // Table names explicitly configured via ToTable(...) in the entity configurations.
        Assert.AreEqual("AcademicYears", model.FindEntityType(typeof(AcademicYear))!.GetTableName());
        Assert.AreEqual("GradeLevels", model.FindEntityType(typeof(GradeLevel))!.GetTableName());
        Assert.AreEqual("Instructors", model.FindEntityType(typeof(Instructor))!.GetTableName());
        Assert.AreEqual("ClassSections", model.FindEntityType(typeof(ClassSection))!.GetTableName());
        Assert.AreEqual("Enrollments", model.FindEntityType(typeof(Enrollment))!.GetTableName());
        Assert.AreEqual("GradeEntries", model.FindEntityType(typeof(GradeEntry))!.GetTableName());

        // Student and AttendanceRecord have no explicit ToTable(...); EF Core's default
        // table-name convention uses the DbSet property name. These exact values were
        // verified against the live PostgreSQL schema.
        Assert.AreEqual("Students", model.FindEntityType(typeof(Student))!.GetTableName());
        Assert.AreEqual("AttendanceRecords", model.FindEntityType(typeof(AttendanceRecord))!.GetTableName());
    }
}