using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Infrastructure.Persistence;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class TenantIsolationTests
{
    private static AppDbContext CreateContext(string dbName, string tenantId)
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenantId);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options, tenantContext);
    }

    [TestMethod]
    public void SaveChanges_StampsTenantIdFromContext()
    {
        using var db = CreateContext(Guid.NewGuid().ToString(), "tenant-a");
        var student = new Student { FirstName = "A", LastName = "B", Email = "a@example.test" };
        db.Students.Add(student);
        db.SaveChanges();
        Assert.AreEqual("tenant-a", student.TenantId);
    }

    [TestMethod]
    public void QueryFilter_HidesOtherTenantsRecords()
    {
        var dbName = Guid.NewGuid().ToString();
        using var a = CreateContext(dbName, "tenant-a");
        a.Students.Add(new Student { FirstName = "A", LastName = "B", Email = "a@example.test" });
        a.SaveChanges();

        using var b = CreateContext(dbName, "tenant-b");
        Assert.AreEqual(0, b.Students.Count());
    }

    [TestMethod]
    public void SaveChanges_Added_OverwritesSpoofedTenantId()
    {
        using var db = CreateContext(Guid.NewGuid().ToString(), "tenant-a");
        var student = new Student { FirstName = "A", LastName = "B", Email = "a@example.test", TenantId = "tenant-b" };
        db.Students.Add(student);
        db.SaveChanges();
        Assert.AreEqual("tenant-a", student.TenantId);
    }

    [TestMethod]
    public void SaveChanges_Modified_CrossTenant_FailsClosed()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant("tenant-a");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new AppDbContext(options, tenantContext);
        db.Students.Add(new Student { FirstName = "A", LastName = "B", Email = "a@example.test" });
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var loaded = db.Students.First();
        loaded.FirstName = "Changed";
        // Simulate tenant B (e.g. a spoofed payload) trying to modify a
        // tenant-a row: the guard must reject based on the original DB value.
        tenantContext.SetTenant("tenant-b");
        try
        {
            db.SaveChanges();
            Assert.Fail("Expected InvalidOperationException for cross-tenant modification.");
        }
        catch (InvalidOperationException)
        {
            // Expected: cross-tenant modification blocked.
        }
    }

    [TestMethod]
    public void SaveChanges_WithoutResolvedTenant_FailsClosed()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var db = new AppDbContext(options); // UnresolvedTenantContext
        db.Students.Add(new Student { FirstName = "A", LastName = "B", Email = "a@example.test" });
        try
        {
            db.SaveChanges();
            Assert.Fail("Expected InvalidOperationException for unresolved tenant.");
        }
        catch (InvalidOperationException)
        {
            // Expected: fail-closed.
        }
    }
}
