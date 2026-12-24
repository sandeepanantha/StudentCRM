using Microsoft.AspNetCore.Http;
using StudentCrm.Api.Middleware;
using Xunit;
using System;
using System.Text.Json;

namespace Api.Tests;

public class AuthStructuredLogTests
{
    private static DefaultHttpContext Ctx(string ip = "192.168.1.1, 10.0.0.1", string? ua = "Mozilla/5.0", string id = "req-123")
    {
        var c = new DefaultHttpContext();
        c.Request.Headers["X-Forwarded-For"] = ip;
        if (ua is not null) c.Request.Headers["User-Agent"] = ua;
        c.TraceIdentifier = id;
        return c;
    }

    [Fact]
    public void SerializeSuccess_ReturnsExpectedJson()
    {
        var json = AuthStructuredLog.SerializeSuccess(Ctx(), "testuser", 123);
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        Assert.Equal("backend", r.GetProperty("service").GetString());
        Assert.Equal("auth.login.success", r.GetProperty("event").GetString());
        Assert.Equal("testuser", r.GetProperty("username").GetString());
        Assert.Equal(123, r.GetProperty("user_id").GetInt32());
        Assert.Equal("192.168.1.1", r.GetProperty("source_ip").GetString());
        Assert.Equal("Mozilla/5.0", r.GetProperty("user_agent").GetString());
        Assert.True(r.GetProperty("failure_reason").ValueKind == JsonValueKind.Null);
        Assert.Equal("req-123", r.GetProperty("request_id").GetString());
    }

    [Fact]
    public void SerializeFailure_ReturnsExpectedJson()
    {
        var json = AuthStructuredLog.SerializeFailure(Ctx(id: "req-456"), "testuser", 123, "invalid_password");
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        Assert.Equal("auth.login.failure", r.GetProperty("event").GetString());
        Assert.Equal("invalid_password", r.GetProperty("failure_reason").GetString());
        Assert.Equal("192.168.1.1", r.GetProperty("source_ip").GetString());
    }

    [Fact]
    public void GetClientIp_ReturnsFirstXForwardedFor()
        => Assert.Equal("192.168.1.1", AuthStructuredLog.GetClientIp(Ctx()));

    [Fact]
    public void GetClientIp_ReturnsRemoteIpAddressWhenNoXForwardedFor()
    {
        var c = new DefaultHttpContext();
        c.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("10.0.0.5");
        Assert.Equal("10.0.0.5", AuthStructuredLog.GetClientIp(c));
    }

    [Fact]
    public void GetUserAgent_ReturnsDefaultWhenNoHeader()
    {
        var c = new DefaultHttpContext();
        Assert.Equal("unknown", AuthStructuredLog.GetUserAgent(c));
    }
}
