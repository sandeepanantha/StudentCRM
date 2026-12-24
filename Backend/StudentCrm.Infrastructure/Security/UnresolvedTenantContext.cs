using StudentCrm.Application.Interfaces;

namespace StudentCrm.Infrastructure.Security;

/// <summary>
/// Fallback ITenantContext for AppDbContext instances constructed without DI
/// (e.g. design-time / tests). Never resolved; SaveChanges enforcement must
/// fail closed when used with a tenant-scoped write.
/// </summary>
public class UnresolvedTenantContext : ITenantContext
{
    public string? TenantId => null;
    public bool IsResolved => false;
    public bool IsSystemScope => false;

    public void SetTenant(string? tenantId) { }
    public IDisposable BeginSystemScope() => new NoopDisposable();
    public void Reset() { }

    private sealed class NoopDisposable : IDisposable
    {
        public void Dispose() { }
    }
}
