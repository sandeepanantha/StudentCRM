using System; using System.Threading; using System.Collections.Generic;

namespace StudentCrm.Application.Interfaces
{
    public interface ITenantContext
    {
        string? TenantId { get; }
        bool IsResolved { get; }
        bool IsSystemScope { get; }
        void SetTenant(string? tenantId);
        IDisposable BeginSystemScope();
        void Reset();
    }
}