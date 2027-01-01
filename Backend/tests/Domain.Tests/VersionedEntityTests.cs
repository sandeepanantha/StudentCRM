using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class VersionedEntityTests
{
    [TestMethod]
    public void Student_DefaultsToVersion1()
    {
        var student = new Student { FirstName = "A", LastName = "B", Email = "a@b.c" };
        Assert.AreEqual(1L, student.Version);
    }

    [TestMethod]
    public void ConcurrencyConflictException_CarriesVersions()
    {
        var ex = new ConcurrencyConflictException("Student", Guid.Empty, 1, 2);
        Assert.AreEqual(1L, ex.ExpectedVersion);
        Assert.AreEqual(2L, ex.CurrentVersion);
    }
}
