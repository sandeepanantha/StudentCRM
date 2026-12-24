using System;

namespace StudentCrm.Domain.Entities
{
    public interface IMustHaveTenant
    {
        string TenantId { get; set; }
    }
}
