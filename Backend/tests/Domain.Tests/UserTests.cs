using StudentCrm.Domain.Entities;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class UserTests
{
    [TestMethod]
    public void Constructor_NormalizesEmailAndTrimsUsername()
    {
        var user = new User("Admin", " ADMIN@Example.Test ", "Ada", "Admin", "hash", UserRole.Admin);

        Assert.AreEqual("Admin", user.Username);
        Assert.AreEqual("admin@example.test", user.Email);
        Assert.IsTrue(user.IsActive);
    }

    [TestMethod]
    public void Constructor_EmptyUsername_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(" ", "a@b.test", "Ada", "Admin", "hash", UserRole.Admin));
    }

    [TestMethod]
    public void RecordLogin_SetsLastLoginAt()
    {
        var user = new User("alice", "alice@example.test", "Alice", "Johnson", "hash", UserRole.Student);
        Assert.IsNull(user.LastLoginAt);
        user.RecordLogin();
        Assert.IsNotNull(user.LastLoginAt);
    }

    [TestMethod]
    public void SetActive_TogglesIsActive()
    {
        var user = new User("alice", "alice@example.test", "Alice", "Johnson", "hash", UserRole.Student);
        user.SetActive(false);
        Assert.IsFalse(user.IsActive);
    }
}
