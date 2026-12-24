using Microsoft.AspNetCore.Http;
using StudentCrm.Application.Interfaces;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Api.Middleware;

/// <summary>
/// Resolves the tenant for the current request exclusively from the
/// <see cref="Auth0Claims.TenantId"/> claim on the verified Auth0 JWT.
/// Tenant identity is NEVER read from headers (including X-Tenant-Id),
/// route parameters, query strings, or request payloads — those are
/// attacker-controlled. Authenticated requests to non-anonymous paths
/// without a valid tenant claim are rejected with 403 (fail-closed).
/// </summary>
public class TenantContextMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ITenantContext _tenantContext;

    public TenantContextMiddleware(RequestDelegate next, ITenantContext tenantContext)
    {
        _next = next;
        _tenantContext = tenantContext;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _tenantContext.Reset();

        var tenantId = context.User.FindFirst(Auth0Claims.TenantId)?.Value;

        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            _tenantContext.SetTenant(tenantId);
        }

        if (context.User.Identity?.IsAuthenticated == true && !_tenantContext.IsResolved
            && !IsAnonymousPath(context.Request.Path))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Access denied: Tenant ID required.");
            return;
        }

        await _next(context);
    }

    private static bool IsAnonymousPath(PathString path)
    {
        var value = path.Value ?? string.Empty;
        return value.StartsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("/api/auth/register", StringComparison.OrdinalIgnoreCase);
    }
}
