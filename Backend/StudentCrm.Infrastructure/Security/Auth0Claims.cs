namespace StudentCrm.Infrastructure.Security;

/// <summary>
/// Namespaced claim types injected by the Auth0 Post-Login Action
/// (see auth0/post-login-action.js). The backend must only ever read
/// tenant identity from these claims on a verified JWT — never from
/// headers, route parameters, query strings, or request payloads.
/// </summary>
public static class Auth0Claims
{
    /// <summary>Namespace prefix for all custom claims. Keep in sync with the Post-Login Action.</summary>
    public const string Namespace = "https://studentcrm/";

    public const string TenantId = Namespace + "tenant_id";
    public const string Roles = Namespace + "roles";
    public const string Permissions = Namespace + "permissions";
}
