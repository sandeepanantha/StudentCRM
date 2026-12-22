using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class AttendanceRepositoryTests
{
    private static readonly Guid Student1 = Guid.NewGuid();
    private static readonly Guid Student2 = Guid.NewGuid();

    private InfrastructureTestDb _db = null!;
    private AttendanceRepository _repository = null!;
    private ClassSection _section = null!;
    private ClassSection _otherSection = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new AttendanceRepository(_db.Context);
        _section = _db.SeedClassSection(name: "Algebra I");
        _otherSection = _db.SeedClassSection(name: "Chemistry");
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    private static AttendanceRecord NewRecord(Guid studentId, int classSectionId, DateOnly date,
        AttendanceType type = AttendanceType.Present) =>
        new(studentId, classSectionId, date, type);

    [TestMethod]
    public async Task AddAsync_PersistsRecord()
    {
        var record = await _repository.AddAsync(NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        Assert.IsTrue(record.Id > 0);
        var all = await _repository.GetAllAsync();
        Assert.HasCount(1, all);
    }

    [TestMethod]
    public async Task BulkAddAsync_PersistsAllRecords()
    {
        var date = new DateOnly(2024, 9, 2);
        var records = new[]
        {
            NewRecord(Student1, _section.Id, date),
            NewRecord(Student2, _section.Id, date),
            NewRecord(Student1, _otherSection.Id, date)
        };

        var saved = await _repository.BulkAddAsync(records);

        Assert.HasCount(3, saved);
        Assert.HasCount(3, await _repository.GetAllAsync());
        Assert.IsTrue(saved.All(r => r.Id > 0));
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingRecord_ReturnsRecord()
    {
        var record = await _repository.AddAsync(NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        var found = await _repository.GetByIdAsync(record.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(record.Id, found!.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_MissingRecord_ReturnsNull()
    {
        Assert.IsNull(await _repository.GetByIdAsync(999));
    }

    [TestMethod]
    public async Task UpdateAsync_ChangesArePersisted()
    {
        var record = await _repository.AddAsync(NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        record.Update(Student1, _section.Id, new DateOnly(2024, 9, 2), AttendanceType.Absent, "sick");
        await _repository.UpdateAsync(record);

        var found = await _repository.GetByIdAsync(record.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual(AttendanceType.Absent, found!.Type);
        Assert.AreEqual("sick", found.Notes);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingRecord_ReturnsTrueAndRemoves()
    {
        var record = await _repository.AddAsync(NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 2)));

        var deleted = await _repository.DeleteAsync(record.Id);

        Assert.IsTrue(deleted);
        Assert.HasCount(0, await _repository.GetAllAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingRecord_ReturnsFalse()
    {
        Assert.IsFalse(await _repository.DeleteAsync(999));
    }

    [TestMethod]
    public async Task GetAttendanceForStudentAsync_FiltersByStudent()
    {
        var date = new DateOnly(2024, 9, 2);
        await _repository.BulkAddAsync(new[]
        {
            NewRecord(Student1, _section.Id, date),
            NewRecord(Student2, _section.Id, date),
            NewRecord(Student1, _otherSection.Id, date)
        });

        var ct = CancellationToken.None;
        var records = await _repository.GetAttendanceForStudentAsync(Student1, ct);

        Assert.HasCount(2, records);
        Assert.IsTrue(records.All(r => r.StudentId == Student1));
    }

    [TestMethod]
    public async Task GetAttendanceForClassSectionAsync_FiltersBySection()
    {
        var date = new DateOnly(2024, 9, 2);
        await _repository.BulkAddAsync(new[]
        {
            NewRecord(Student1, _section.Id, date),
            NewRecord(Student2, _otherSection.Id, date)
        });

        var ct = CancellationToken.None;
        var records = await _repository.GetAttendanceForClassSectionAsync(_section.Id, ct);

        Assert.HasCount(1, records);
        Assert.AreEqual(_section.Id, records.Single().ClassSectionId);
    }

    [TestMethod]
    public async Task GetAttendanceForDateAsync_FiltersByDate()
    {
        await _repository.BulkAddAsync(new[]
        {
            NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 2)),
            NewRecord(Student1, _section.Id, new DateOnly(2024, 9, 3))
        });

        var ct = CancellationToken.None;
        var records = await _repository.GetAttendanceForDateAsync(new DateOnly(2024, 9, 2), ct);

        Assert.HasCount(1, records);
        Assert.AreEqual(new DateOnly(2024, 9, 2), records.Single().Date);
    }

    [TestMethod]
    public async Task GetAttendanceForDateAndClassSectionAsync_FiltersByBoth()
    {
        var date = new DateOnly(2024, 9, 2);
        await _repository.BulkAddAsync(new[]
        {
            NewRecord(Student1, _section.Id, date),
            NewRecord(Student1, _otherSection.Id, date),
            NewRecord(Student2, _section.Id, new DateOnly(2024, 9, 3))
        });

        var ct = CancellationToken.None;
        var records = await _repository.GetAttendanceForDateAndClassSectionAsync(date, _section.Id, ct);

        Assert.HasCount(1, records);
        Assert.AreEqual(_section.Id, records.Single().ClassSectionId);
        Assert.AreEqual(date, records.Single().Date);
    }
}