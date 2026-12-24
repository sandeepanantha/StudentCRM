using System;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Infrastructure.Security
{
    public class TenantContext : ITenantContext
    {
        private string? _tenantId;
        private bool _isResolved;
        private bool _isSystemScope;
        private readonly object _lock = new();

        public string? TenantId => _tenantId;
        public bool IsResolved => _isResolved;
        public bool IsSystemScope => _isSystemScope;

        public void SetTenant(string? tenantId)
        {
            lock (_lock)
            {
                if (tenantId == null)
                {
                    _tenantId = null;
                    _isResolved = false;
                }
                else
                {
                    _tenantId = tenantId;
                    _isResolved = true;
                }
            }
        }

        public IDisposable BeginSystemScope()
        {
            lock (_lock)
            {
                var wasSystemScope = _isSystemScope;
                _isSystemScope = true;
                return new DisposableAction(() =>
                {
                    _isSystemScope = wasSystemScope;
                });
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _tenantId = null;
                _isResolved = false;
                _isSystemScope = false;
            }
        }
    }

    internal class DisposableAction : IDisposable
    {
        private readonly Action _action;

        public DisposableAction(Action action)
        {
            _action = action;
        }

        public void Dispose()
        {
            _action();
        }
    }
}