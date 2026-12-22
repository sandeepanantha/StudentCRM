using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class ClassSectionRepositoryTests
{
    private InfrastructureTestDb _db = null!;
    private ClassSectionRepository _repository = null!;
    private AcademicYear _year = null!;
    private GradeLevel _level = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new ClassSectionRepository(_db.Context);
        _year = _db.SeedAcademicYear();
        _level = _db.SeedGradeLevel();
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    private ClassSection NewSection(string name = "Algebra I", int? instructorId = null) =>
        new(name, null, _year.Id, _level.Id, instructorId,
            new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30));

    [TestMethod]
    public async Task AddAsync_PersistsClassSection()
    {
        var section = await _repository.AddAsync(NewSection());

        Assert.IsTrue(section.Id > 0);
        var all = await _repository.GetAllAsync();
        Assert.HasCount(1, all);
        Assert.AreEqual("Algebra I", all.Single().Name);
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingSection_ReturnsSection()
    {
        var section = await _repository.AddAsync(NewSection());

        var found = await _repository.GetByIdAsync(section.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(section.Id, found!.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_MissingSection_ReturnsNull()
    {
        Assert.IsNull(await _repository.GetByIdAsync(999));
    }

    [TestMethod]
    public async Task UpdateAsync_ChangesArePersisted()
    {
        var section = await _repository.AddAsync(NewSection());

        section.Update("Geometry", "Desc", _year.Id, _level.Id, null,
            new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30), isActive: true);
        await _repository.UpdateAsync(section);

        var found = await _repository.GetByIdAsync(section.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual("Geometry", found!.Name);
        Assert.IsTrue(found.IsActive);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingSection_ReturnsTrueAndRemoves()
    {
        var section = await _repository.AddAsync(NewSection());

        var deleted = await _repository.DeleteAsync(section.Id);

        Assert.IsTrue(deleted);
        Assert.HasCount(0, await _repository.GetAllAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingSection_ReturnsFalse()
    {
        Assert.IsFalse(await _repository.DeleteAsync(999));
    }

    [TestMethod]
    public async Task GetClassSectionsByAcademicYearAsync_FiltersByYear()
    {
        var otherYear = _db.SeedAcademicYear("2025-2026");
        await _repository.AddAsync(NewSection("Algebra I"));
        await _repository.AddAsync(new ClassSection("Chemistry", null, otherYear.Id, _level.Id, null,
            new DateOnly(2025, 9, 1), new DateOnly(2026, 6, 30)));

        var ct = CancellationToken.None;
        var sections = await _repository.GetClassSectionsByAcademicYearAsync(_year.Id, ct);

        Assert.HasCount(1, sections);
        Assert.AreEqual("Algebra I", sections.Single().Name);
    }
}