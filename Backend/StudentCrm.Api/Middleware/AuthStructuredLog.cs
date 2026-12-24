using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace StudentCrm.Api.Middleware;

public static class AuthStructuredLog
{
    public static string GetClientIp(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var headers))
        {
            var first = headers.ToString().Split(',').FirstOrDefault()?.Trim();
            if (!string.IsNullOrWhiteSpace(first)) return first;
        }
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    public static string GetUserAgent(HttpContext context)
        => context.Request.Headers.TryGetValue("User-Agent", out var ua) && !string.IsNullOrWhiteSpace(ua.ToString())
            ? ua.ToString() : "unknown";

    public static string SerializeSuccess(HttpContext context, string username, int? userId)
    {
        var entry = new AuthLog(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"), "backend",
            "auth.login.success", username, userId, GetClientIp(context), GetUserAgent(context), null, context.TraceIdentifier);
        return JsonSerializer.Serialize(entry, new JsonSerializerOptions { WriteIndented = false });
    }

    public static string SerializeFailure(HttpContext context, string username, int? userId, string? failureReason)
    {
        var entry = new AuthLog(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"), "backend",
            "auth.login.failure", username, userId, GetClientIp(context), GetUserAgent(context), failureReason, context.TraceIdentifier);
        return JsonSerializer.Serialize(entry, new JsonSerializerOptions { WriteIndented = false });
    }

    public static void WriteSuccess(HttpContext context, string username, int? userId)
        => Console.Out.WriteLine(SerializeSuccess(context, username, userId));

    public static void WriteFailure(HttpContext context, string username, int? userId, string? failureReason)
        => Console.Out.WriteLine(SerializeFailure(context, username, userId, failureReason));

    public sealed record AuthLog(
        [property: JsonPropertyName("timestamp")] string Timestamp,
        [property: JsonPropertyName("service")] string Service,
        [property: JsonPropertyName("event")] string Event,
        [property: JsonPropertyName("username")] string? Username,
        [property: JsonPropertyName("user_id")] int? UserId,
        [property: JsonPropertyName("source_ip")] string SourceIp,
        [property: JsonPropertyName("user_agent")] string UserAgent,
        [property: JsonPropertyName("failure_reason")] string? FailureReason,
        [property: JsonPropertyName("request_id")] string RequestId);
}
