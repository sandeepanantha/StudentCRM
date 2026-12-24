using StudentCrm.Infrastructure.Persistence;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Infrastructure.Tests;

[TestClass]
public class TenantRlsInterceptorTests
{
    [TestMethod]
    public void ResolveTenantId_Resolved_ReturnsTenant()
    {
        var ctx = new TenantContext();
        ctx.SetTenant("tenant-a");
        Assert.AreEqual("tenant-a", TenantRlsSettings.ResolveTenantId(ctx));
    }

    [TestMethod]
    public void ResolveTenantId_Unresolved_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, TenantRlsSettings.ResolveTenantId(new TenantContext()));
    }

    [TestMethod]
    public void ResolveTenantId_BlankTenant_ReturnsEmptyString()
    {
        var ctx = new TenantContext();
        ctx.SetTenant("  ");
        Assert.AreEqual(string.Empty, TenantRlsSettings.ResolveTenantId(ctx));
    }

    [TestMethod]
    public void ResolveTenantId_AfterReset_ReturnsEmptyString()
    {
        var ctx = new TenantContext();
        ctx.SetTenant("tenant-a");
        ctx.Reset();
        Assert.AreEqual(string.Empty, TenantRlsSettings.ResolveTenantId(ctx));
    }
}
