using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class EnrollmentRepositoryTests
{
    private static readonly Guid Student1 = Guid.NewGuid();
    private static readonly Guid Student2 = Guid.NewGuid();
    private static readonly Guid Student3 = Guid.NewGuid();

    private InfrastructureTestDb _db = null!;
    private EnrollmentRepository _repository = null!;
    private ClassSection _section = null!;
    private ClassSection _otherSection = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new EnrollmentRepository(_db.Context);
        _section = _db.SeedClassSection(name: "Algebra I");
        _otherSection = _db.SeedClassSection(name: "Chemistry");
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    [TestMethod]
    public async Task AddAsync_PersistsEnrollment()
    {
        var enrollment = await _repository.AddAsync(
            new Enrollment(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        Assert.IsTrue(enrollment.Id > 0);
        Assert.IsTrue(enrollment.IsActive);
    }

    [TestMethod]
    public async Task GetEnrollmentByStudentAndClass_Existing_ReturnsEnrollment()
    {
        await _repository.AddAsync(new Enrollment(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        var found = await _repository.GetEnrollmentByStudentAndClassAsync(Student1, _section.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(Student1, found!.StudentId);
        Assert.AreEqual(_section.Id, found.ClassSectionId);
    }

    [TestMethod]
    public async Task GetEnrollmentByStudentAndClass_Missing_ReturnsNull()
    {
        var found = await _repository.GetEnrollmentByStudentAndClassAsync(Student1, _section.Id);
        Assert.IsNull(found);
    }

    [TestMethod]
    public async Task GetEnrollmentsByClass_FiltersBySection()
    {
        await _repository.AddAsync(new Enrollment(Student1, _section.Id, new DateOnly(2024, 9, 2)));
        await _repository.AddAsync(new Enrollment(Student2, _section.Id, new DateOnly(2024, 9, 2)));
        await _repository.AddAsync(new Enrollment(Student3, _otherSection.Id, new DateOnly(2024, 9, 2)));

        var enrollments = await _repository.GetEnrollmentsByClassAsync(_section.Id);

        Assert.HasCount(2, enrollments);
        Assert.IsTrue(enrollments.All(e => e.ClassSectionId == _section.Id));
    }

    [TestMethod]
    public async Task GetActiveEnrollmentsByAcademicYearAsync_FiltersByYearAndActiveStatus()
    {
        var sectionEnrollment = await _repository.AddAsync(
            new Enrollment(Student1, _section.Id, new DateOnly(2024, 9, 2)));
        await _repository.AddAsync(new Enrollment(Student2, _otherSection.Id, new DateOnly(2024, 9, 2)));

        // Withdraw one enrollment in the target year; it must be excluded.
        sectionEnrollment.Withdraw(new DateOnly(2024, 10, 1));
        var activeEnrollment = await _repository.AddAsync(
            new Enrollment(Student3, _section.Id, new DateOnly(2024, 9, 2)));
        _db.Context.SaveChanges();

        var enrollments = await _repository
            .GetActiveEnrollmentsByAcademicYearAsync(_section.AcademicYearId, CancellationToken.None);

        Assert.HasCount(1, enrollments);
        Assert.AreEqual(activeEnrollment.Id, enrollments.Single().Id);
        Assert.IsTrue(enrollments.Single().IsActive);
    }
}