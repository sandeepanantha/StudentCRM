using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class AppDbContextTests
{
    [TestMethod]
    public void Model_MapsAllExpectedEntities()
    {
        using var db = new InfrastructureTestDb();
        var model = db.Context.Model;

        Assert.HasCount(10, model.GetEntityTypes());
        foreach (var clrType in new[]
        {
            typeof(Student), typeof(AcademicYear), typeof(GradeLevel), typeof(Instructor),
            typeof(ClassSection), typeof(Enrollment), typeof(AttendanceRecord), typeof(GradeEntry), typeof(User), typeof(Booking)
        })
        {
            Assert.IsNotNull(model.FindEntityType(clrType), $"{clrType.Name} should be mapped.");
        }
    }

    [TestMethod]
    public void Student_TenantId_Email_HasUniqueCompositeIndex()
    {
        using var db = new InfrastructureTestDb();
        var student = db.Context.Model.FindEntityType(typeof(Student))!;

        var emailIndex = student.GetIndexes()
            .SingleOrDefault(i => i.Properties.Select(p => p.Name).SequenceEqual(new[] { "TenantId", "Email" }));

        Assert.IsNotNull(emailIndex, "Student should have a composite index on (TenantId, Email).");
        Assert.IsTrue(emailIndex!.IsUnique, "The (TenantId, Email) index should be unique.");
    }

    [TestMethod]
    public void Student_StringLengths_MatchConfiguration()
    {
        using var db = new InfrastructureTestDb();
        var student = db.Context.Model.FindEntityType(typeof(Student))!;

        Assert.AreEqual(100, student.FindProperty("FirstName")!.GetMaxLength());
        Assert.AreEqual(100, student.FindProperty("LastName")!.GetMaxLength());
        Assert.AreEqual(255, student.FindProperty("Email")!.GetMaxLength());
        Assert.IsTrue(student.FindProperty("GradeLevelId")!.IsNullable,
            "GradeLevelId is optional on Student.");
    }

    [TestMethod]
    public void ClassSection_ForeignKeyDeleteBehaviors_AreConfigured()
    {
        using var db = new InfrastructureTestDb();
        var classSection = db.Context.Model.FindEntityType(typeof(ClassSection))!;

        var academicYearFk = classSection
            .GetForeignKeys()
            .Single(fk => fk.Properties.Single().Name == "AcademicYearId");
        Assert.AreEqual(DeleteBehavior.Cascade, academicYearFk.DeleteBehavior);

        var gradeLevelFk = classSection
            .GetForeignKeys()
            .Single(fk => fk.Properties.Single().Name == "GradeLevelId");
        Assert.AreEqual(DeleteBehavior.Cascade, gradeLevelFk.DeleteBehavior);

        var instructorFk = classSection
            .GetForeignKeys()
            .Single(fk => fk.Properties.Single().Name == "InstructorId");
        Assert.AreEqual(DeleteBehavior.SetNull, instructorFk.DeleteBehavior);
        Assert.IsFalse(instructorFk.IsRequired, "Instructor relationship is optional.");
    }

    [TestMethod]
    public void Enrollment_ClassSectionRelationship_IsRequiredCascade()
    {
        using var db = new InfrastructureTestDb();
        var enrollment = db.Context.Model.FindEntityType(typeof(Enrollment))!;

        var fk = enrollment.GetForeignKeys().Single();
        Assert.AreEqual("ClassSectionId", fk.Properties.Single().Name);
        Assert.IsTrue(fk.IsRequired);
        Assert.AreEqual(DeleteBehavior.Cascade, fk.DeleteBehavior);
    }

    // Note: the following are properties of a real relational engine (Npgsql/PostgreSQL in
    // production) and are not covered by this in-memory suite, because the EF Core in-memory
    // provider does not provide them:
    //   - Runtime constraint enforcement (e.g. rejecting a duplicate student Email via the
    //     UNIQUE index, or an AttendanceRecord with a missing ClassSection via FOREIGN KEY).
    //   - Relational schema metadata such as configured table names (GetTableName).
    // The model configuration itself — entities, the unique index on Email, foreign keys and
    // their delete behaviors, and string lengths — is still verified by the tests above.
}