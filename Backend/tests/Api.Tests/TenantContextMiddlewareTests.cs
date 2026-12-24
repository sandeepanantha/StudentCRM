using System;
using Microsoft.AspNetCore.Http;
using StudentCrm.Api.Middleware;
using StudentCrm.Api.Security;
using StudentCrm.Infrastructure.Security;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace Api.Tests;

public class TenantContextMiddlewareTests
{
    private static (TenantContextMiddleware, TenantContext) Create(RequestDelegate next)
    {
        var tenantContext = new TenantContext();
        return (new TenantContextMiddleware(next, tenantContext), tenantContext);
    }

    private static ClaimsPrincipal Authenticated(params Claim[] claims)
        => new(new ClaimsIdentity(claims, "Auth0"));

    [Fact]
    public async Task NamespacedClaim_SetsTenantAndCallsNext()
    {
        bool nextCalled = false;
        var (middleware, tenantContext) = Create(_ => { nextCalled = true; return Task.CompletedTask; });
        var context = new DefaultHttpContext();
        context.User = Authenticated(new Claim(Auth0Claims.TenantId, "tenant-a"));
        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
        Assert.Equal("tenant-a", tenantContext.TenantId);
        Assert.True(tenantContext.IsResolved);
    }

    [Fact]
    public async Task AuthenticatedWithoutTenantClaim_Returns403()
    {
        bool nextCalled = false;
        var (middleware, tenantContext) = Create(_ => { nextCalled = true; return Task.CompletedTask; });
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/students";
        context.User = Authenticated(new Claim("sub", "1"));
        await middleware.InvokeAsync(context);
        Assert.False(nextCalled);
        Assert.Equal(403, context.Response.StatusCode);
    }

    [Fact]
    public async Task HeaderTenantId_IsNeverTrusted()
    {
        bool nextCalled = false;
        var (middleware, tenantContext) = Create(_ => { nextCalled = true; return Task.CompletedTask; });
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/students";
        context.Request.Headers["X-Tenant-Id"] = "tenant-b";
        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
        Assert.False(tenantContext.IsResolved);
    }

    [Fact]
    public async Task AnonymousAuthEndpoints_PassThroughUnresolved()
    {
        bool nextCalled = false;
        var (middleware, tenantContext) = Create(_ => { nextCalled = true; return Task.CompletedTask; });
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/auth/login";
        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
        Assert.False(tenantContext.IsResolved);
    }

    [Fact]
    public async Task AnonymousNonAuthRequest_PassesThroughUnresolved()
    {
        bool nextCalled = false;
        var (middleware, tenantContext) = Create(_ => { nextCalled = true; return Task.CompletedTask; });
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/students";
        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
        Assert.False(tenantContext.IsResolved);
    }
}

public class HttpTenantProviderTests
{
    private static HttpTenantProvider Provider(ClaimsPrincipal? user)
    {
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = user } };
        return new HttpTenantProvider(accessor);
    }

    [Fact]
    public void ReturnsNamespacedClaim()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(Auth0Claims.TenantId, "tenant-a") }, "Auth0"));
        Assert.Equal("tenant-a", Provider(user).TenantId);
    }

    [Fact]
    public void MissingClaim_ThrowsUnauthorized()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("sub", "1") }, "Auth0"));
        Assert.Throws<UnauthorizedAccessException>(() => _ = Provider(user).TenantId);
    }

    [Fact]
    public void Unauthenticated_ThrowsUnauthorized()
    {
        Assert.Throws<UnauthorizedAccessException>(() => _ = Provider(null).TenantId);
    }
}
