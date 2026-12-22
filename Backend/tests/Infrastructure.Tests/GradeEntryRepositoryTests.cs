using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class GradeEntryRepositoryTests
{
    private static readonly Guid Student1 = Guid.NewGuid();
    private static readonly Guid Student2 = Guid.NewGuid();

    private InfrastructureTestDb _db = null!;
    private GradeEntryRepository _repository = null!;
    private ClassSection _section = null!;
    private ClassSection _otherSection = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new GradeEntryRepository(_db.Context);
        _section = _db.SeedClassSection(name: "Algebra I");
        _otherSection = _db.SeedClassSection(name: "Chemistry");
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    private static GradeEntry NewEntry(Guid studentId, int classSectionId, string assignment = "Quiz 1",
        decimal? score = 85m, string? letter = "B") =>
        new(studentId, classSectionId, assignment, score, letter, new DateOnly(2024, 9, 10));

    [TestMethod]
    public async Task AddAsync_PersistsGradeEntry()
    {
        var entry = await _repository.AddAsync(NewEntry(Student1, _section.Id));

        Assert.IsTrue(entry.Id > 0);
        var all = await _repository.GetAllAsync();
        Assert.HasCount(1, all);
        Assert.AreEqual(85m, all.Single().Score);
    }

    [TestMethod]
    public async Task BulkAddAsync_PersistsAllEntries()
    {
        var entries = new[]
        {
            NewEntry(Student1, _section.Id, "Quiz 1"),
            NewEntry(Student1, _section.Id, "Quiz 2"),
            NewEntry(Student2, _otherSection.Id, "Quiz 1")
        };

        var saved = await _repository.BulkAddAsync(entries);

        Assert.HasCount(3, saved);
        Assert.HasCount(3, await _repository.GetAllAsync());
        Assert.IsTrue(saved.All(e => e.Id > 0));
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingEntry_ReturnsEntry()
    {
        var entry = await _repository.AddAsync(NewEntry(Student1, _section.Id));

        var found = await _repository.GetByIdAsync(entry.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(entry.Id, found!.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_MissingEntry_ReturnsNull()
    {
        Assert.IsNull(await _repository.GetByIdAsync(999));
    }

    [TestMethod]
    public async Task UpdateAsync_ChangesArePersisted()
    {
        var entry = await _repository.AddAsync(NewEntry(Student1, _section.Id, score: 60m, letter: "D"));

        entry.Update(Student1, _section.Id, "Quiz 1", 95m, "A", new DateOnly(2024, 9, 10), "graded up");
        await _repository.UpdateAsync(entry);

        var found = await _repository.GetByIdAsync(entry.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual(95m, found!.Score);
        Assert.AreEqual("A", found.LetterGrade);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingEntry_ReturnsTrueAndRemoves()
    {
        var entry = await _repository.AddAsync(NewEntry(Student1, _section.Id));

        var deleted = await _repository.DeleteAsync(entry.Id);

        Assert.IsTrue(deleted);
        Assert.HasCount(0, await _repository.GetAllAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingEntry_ReturnsFalse()
    {
        Assert.IsFalse(await _repository.DeleteAsync(999));
    }

    [TestMethod]
    public async Task GetGradesForStudentAsync_FiltersByStudent()
    {
        await _repository.BulkAddAsync(new[]
        {
            NewEntry(Student1, _section.Id, "Quiz 1"),
            NewEntry(Student2, _section.Id, "Quiz 1"),
            NewEntry(Student1, _otherSection.Id, "Quiz 1")
        });

        var ct = CancellationToken.None;
        var grades = await _repository.GetGradesForStudentAsync(Student1, ct);

        Assert.HasCount(2, grades);
        Assert.IsTrue(grades.All(g => g.StudentId == Student1));
    }

    [TestMethod]
    public async Task GetGradesForClassSectionAsync_FiltersBySection()
    {
        await _repository.BulkAddAsync(new[]
        {
            NewEntry(Student1, _section.Id, "Quiz 1"),
            NewEntry(Student1, _otherSection.Id, "Quiz 1")
        });

        var ct = CancellationToken.None;
        var grades = await _repository.GetGradesForClassSectionAsync(_section.Id, ct);

        Assert.HasCount(1, grades);
        Assert.AreEqual(_section.Id, grades.Single().ClassSectionId);
    }

    [TestMethod]
    public async Task GetFinalGradesForStudentAsync_FiltersByAcademicYear()
    {
        await _repository.BulkAddAsync(new[]
        {
            NewEntry(Student1, _section.Id, "Quiz 1"),
            NewEntry(Student1, _section.Id, "Quiz 2"),
            NewEntry(Student1, _otherSection.Id, "Quiz 1"),
            NewEntry(Student2, _section.Id, "Quiz 1")
        });

        var ct = CancellationToken.None;
        var grades = await _repository.GetFinalGradesForStudentAsync(
            Student1, _section.AcademicYearId, ct);

        Assert.HasCount(2, grades);
        Assert.IsTrue(grades.All(g => g.StudentId == Student1 && g.ClassSectionId == _section.Id));

        var otherYearGrades = await _repository.GetFinalGradesForStudentAsync(
            Student1, _otherSection.AcademicYearId, ct);

        Assert.HasCount(1, otherYearGrades);
        Assert.AreEqual(_otherSection.Id, otherYearGrades.Single().ClassSectionId);
    }
}