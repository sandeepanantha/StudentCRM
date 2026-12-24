using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace StudentCrm.Api.Middleware;

public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        string clientIp = "Unknown";
        if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwarded) && !string.IsNullOrWhiteSpace(forwarded.ToString()))
            clientIp = forwarded.ToString().Split(',')[0].Trim();
        else if (context.Connection.RemoteIpAddress is not null)
            clientIp = context.Connection.RemoteIpAddress.ToString();
        var userAgent = context.Request.Headers.TryGetValue("User-Agent", out var ua) ? ua.ToString() : "unknown";

        await _next(context);

        _logger.LogInformation("Audit log entry: {Method} {Path} {Status} {DurationMs}ms {ClientIp} {UserAgent}",
            context.Request.Method, context.Request.Path, context.Response.StatusCode,
            (DateTime.UtcNow - startTime).TotalMilliseconds, clientIp, userAgent);
    }
}
