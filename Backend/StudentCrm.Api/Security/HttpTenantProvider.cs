using Microsoft.AspNetCore.Http;
using StudentCrm.Application.Interfaces;
using StudentCrm.Infrastructure.Security;

namespace StudentCrm.Api.Security;

/// <summary>
/// Scoped tenant provider backed by <see cref="IHttpContextAccessor"/>.
/// Reads <see cref="Auth0Claims.TenantId"/> from the verified Auth0 JWT
/// (<c>HttpContext.User</c>). Fails closed with
/// <see cref="UnauthorizedAccessException"/> when the request is
/// unauthenticated or the claim is missing/blank — callers must not
/// fall back to headers, route values, or payloads.
/// </summary>
public sealed class HttpTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string TenantId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Unauthenticated request: no verified Auth0 JWT.");

            var tenantId = user.FindFirst(Auth0Claims.TenantId)?.Value;
            if (string.IsNullOrWhiteSpace(tenantId))
                throw new UnauthorizedAccessException(
                    $"Access denied: '{Auth0Claims.TenantId}' claim is missing from the access token.");

            return tenantId;
        }
    }
}
