using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class StudentRepositoryTests
{
    private InfrastructureTestDb _db = null!;
    private StudentRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new StudentRepository(_db.Context);
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    private static Student NewStudent(string email = "student@school.edu") => new()
    {
        FirstName = "Jane",
        LastName = "Doe",
        Email = email
    };

    [TestMethod]
    public async Task AddAsync_PersistsStudent()
    {
        var student = await _repository.AddAsync(NewStudent());

        Assert.IsTrue(student.Id != Guid.Empty);
        var all = await _repository.GetAllAsync();
        Assert.HasCount(1, all);
        Assert.AreEqual(student.Id, all.Single().Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingStudent_ReturnsStudent()
    {
        var student = await _repository.AddAsync(NewStudent());

        var found = await _repository.GetByIdAsync(student.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(student.Id, found!.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_MissingStudent_ReturnsNull()
    {
        var found = await _repository.GetByIdAsync(Guid.NewGuid());
        Assert.IsNull(found);
    }

    [TestMethod]
    public async Task UpdateAsync_ChangesArePersisted()
    {
        var student = await _repository.AddAsync(NewStudent());

        student.LastName = "Smith";
        student.IsActive = false;
        await _repository.UpdateAsync(student);

        var found = await _repository.GetByIdAsync(student.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual("Smith", found!.LastName);
        Assert.IsFalse(found.IsActive);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingStudent_ReturnsTrueAndRemoves()
    {
        var student = await _repository.AddAsync(NewStudent());

        var deleted = await _repository.DeleteAsync(student.Id);

        Assert.IsTrue(deleted);
        Assert.HasCount(0, await _repository.GetAllAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingStudent_ReturnsFalse()
    {
        var deleted = await _repository.DeleteAsync(Guid.NewGuid());
        Assert.IsFalse(deleted);
    }

    [TestMethod]
    public async Task PromoteStudentAsync_ExistingStudent_UpdatesGradeLevel()
    {
        var student = await _repository.AddAsync(NewStudent());
        var level = _db.SeedGradeLevel(10);

        var promoted = await _repository.PromoteStudentAsync(student.Id, level.Id);

        Assert.AreEqual(level.Id, promoted.GradeLevelId);

        var found = await _repository.GetByIdAsync(student.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual(level.Id, found!.GradeLevelId);
    }

    [TestMethod]
    public async Task PromoteStudentAsync_UnknownStudent_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _repository.PromoteStudentAsync(Guid.NewGuid(), 10));
    }
}