namespace StudentCrm.Application.Interfaces;

/// <summary>
/// Resolves the active tenant exclusively from the cryptographically
/// verified Auth0 JWT access token on the current request. Never trust
/// TenantId from headers, route parameters, query strings, or payloads.
/// </summary>
public interface ITenantProvider
{
    /// <summary>
    /// The tenant_id claim from the verified access token.
    /// Throws <see cref="UnauthorizedAccessException"/> (HTTP 403) if the
    /// request is unauthenticated or the claim is missing/empty.
    /// </summary>
    string TenantId { get; }
}
