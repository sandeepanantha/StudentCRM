using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Repositories;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class InstructorRepositoryTests
{
    private InfrastructureTestDb _db = null!;
    private InstructorRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new InfrastructureTestDb();
        _repository = new InstructorRepository(_db.Context);
    }

    [TestCleanup]
    public void Cleanup() => _db.Dispose();

    private static Instructor NewInstructor(string email = "teacher@school.edu") =>
        new("Ada", "Lovelace", email);

    [TestMethod]
    public async Task AddAsync_PersistsInstructor()
    {
        var instructor = await _repository.AddAsync(NewInstructor());

        Assert.IsTrue(instructor.Id > 0);
        var all = await _repository.GetAllAsync();
        Assert.HasCount(1, all);
        Assert.AreEqual("Ada", all.Single().FirstName);
    }

    [TestMethod]
    public async Task GetByIdAsync_ExistingInstructor_ReturnsInstructor()
    {
        var instructor = await _repository.AddAsync(NewInstructor());

        var found = await _repository.GetByIdAsync(instructor.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(instructor.Id, found!.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_MissingInstructor_ReturnsNull()
    {
        Assert.IsNull(await _repository.GetByIdAsync(999));
    }

    [TestMethod]
    public async Task UpdateAsync_ChangesArePersisted()
    {
        var instructor = await _repository.AddAsync(NewInstructor());

        instructor.Update("Grace", "Hopper", "grace@school.edu", null, null, "Computer Science");
        await _repository.UpdateAsync(instructor);

        var found = await _repository.GetByIdAsync(instructor.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual("Grace", found!.FirstName);
        Assert.AreEqual("Computer Science", found.Department);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingInstructor_ReturnsTrueAndRemoves()
    {
        var instructor = await _repository.AddAsync(NewInstructor());

        var deleted = await _repository.DeleteAsync(instructor.Id);

        Assert.IsTrue(deleted);
        Assert.HasCount(0, await _repository.GetAllAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingInstructor_ReturnsFalse()
    {
        Assert.IsFalse(await _repository.DeleteAsync(999));
    }
}