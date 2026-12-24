/**
 * Auth0 Post-Login Action — StudentCRM multi-tenant claim injection.
 *
 * Runs on every successful login. Resolves the *active* tenant for the user
 * and injects namespaced claims into BOTH the ID token and the access token:
 *
 *   https://studentcrm/tenant_id     — the active tenant (zero-trust source
 *                                      for the backend; never trust headers,
 *                                      routes, or request bodies)
 *   https://studentcrm/roles         — e.g. ["TenantAdmin", "TenantMember"]
 *   https://studentcrm/permissions   — e.g. ["read:records", "write:records"]
 *
 * Tenant resolution (first match wins):
 *   1. Auth0 Organizations: event.organization.id — Auth0 itself validates
 *      that the user belongs to the organization before this action runs.
 *   2. event.user.app_metadata.active_tenant_id — for users with multiple
 *      tenants (switch tenant by updating app_metadata, then refresh).
 *   3. event.user.app_metadata.tenant_id — single-tenant users.
 *
 * app_metadata.tenants is an array of
 *   { tenant_id: string, roles: string[], permissions: string[] }
 * used to validate membership for multi-tenant users.
 *
 * If no valid tenant can be resolved, login is denied (fail-closed).
 *
 * Free Tier: no Rules / Custom Databases / paid add-ons required. Works
 * with an Organization or a plain SPA login.
 *
 * Keep the claim URIs in sync with
 * Backend/StudentCrm.Infrastructure/Security/Auth0Claims.cs.
 */

const TENANT_ID_CLAIM = "https://studentcrm/tenant_id";
const ROLES_CLAIM = "https://studentcrm/roles";
const PERMISSIONS_CLAIM = "https://studentcrm/permissions";

function findTenantEntry(appMetadata, tenantId) {
  const tenants = Array.isArray(appMetadata?.tenants) ? appMetadata.tenants : [];
  return tenants.find((t) => t && t.tenant_id === tenantId) || null;
}

function resolveTenant(event) {
  const appMetadata = event.user?.app_metadata || {};

  // 1. Organizations — membership already validated by Auth0.
  if (event.organization?.id) {
    const entry = findTenantEntry(appMetadata, event.organization.id);
    return {
      tenant_id: event.organization.id,
      roles: entry?.roles || ["TenantMember"],
      permissions: entry?.permissions || ["read:records"],
    };
  }

  // 2. Explicit active tenant (multi-tenant users).
  const activeTenantId = appMetadata.active_tenant_id || appMetadata.tenant_id;
  if (!activeTenantId) {
    return null;
  }

  // Validate membership when a tenants list is present.
  if (Array.isArray(appMetadata.tenants) && appMetadata.tenants.length > 0) {
    const entry = findTenantEntry(appMetadata, activeTenantId);
    if (!entry) {
      return null; // user is not a member of the active tenant
    }
    return {
      tenant_id: activeTenantId,
      roles: entry.roles || ["TenantMember"],
      permissions: entry.permissions || ["read:records"],
    };
  }

  // Single-tenant user: trust app_metadata.tenant_id / active_tenant_id.
  return {
    tenant_id: activeTenantId,
    roles: Array.isArray(appMetadata.roles) ? appMetadata.roles : ["TenantMember"],
    permissions: Array.isArray(appMetadata.permissions)
      ? appMetadata.permissions
      : ["read:records"],
  };
}

async function onExecutePostLogin(event, context, api) {
  const tenant = resolveTenant(event);

  if (!tenant || !tenant.tenant_id) {
    return api.access.deny("No active tenant for this user. Contact your administrator.");
  }

  // Inject into both tokens: the access token is what the backend validates,
  // the ID token carries the same claims for the frontend.
  api.idToken.setClaim(TENANT_ID_CLAIM, tenant.tenant_id);
  api.accessToken.setClaim(TENANT_ID_CLAIM, tenant.tenant_id);
  api.idToken.setClaim(ROLES_CLAIM, tenant.roles);
  api.accessToken.setClaim(ROLES_CLAIM, tenant.roles);
  api.idToken.setClaim(PERMISSIONS_CLAIM, tenant.permissions);
  api.accessToken.setClaim(PERMISSIONS_CLAIM, tenant.permissions);
}
