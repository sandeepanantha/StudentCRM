/**
 * Auth0 token plumbing for the API client.
 *
 * The Auth0 session (useAuth0) lives in `src/auth/Auth0Session.tsx`; this
 * module is a small registry so `client.ts` (plain fetch, no React hooks)
 * can obtain a fresh access token without importing React. The session
 * bridge registers a provider via `setAuth0TokenProvider`; `apiRequest`
 * calls `getAuth0AccessToken()` before falling back to the locally stored
 * token, so both Auth0 and local-auth flows work unchanged.
 */

export const TENANT_ID_CLAIM = 'https://studentcrm/tenant_id';
export const ROLES_CLAIM = 'https://studentcrm/roles';
export const PERMISSIONS_CLAIM = 'https://studentcrm/permissions';

export const ACTIVE_TENANT_KEY = 'studentcrm.activeTenant';

export interface Auth0Config {
  domain: string;
  clientId: string;
  audience: string;
}

export function getAuth0Config(): Auth0Config | null {
  const domain = import.meta.env.VITE_AUTH0_DOMAIN as string | undefined;
  const clientId = import.meta.env.VITE_AUTH0_CLIENT_ID as string | undefined;
  const audience = (import.meta.env.VITE_AUTH0_AUDIENCE as string | undefined) ?? '';
  if (!domain || !clientId) return null;
  return { domain, clientId, audience };
}

export function isAuth0Configured(): boolean {
  return getAuth0Config() !== null;
}

type TokenProvider = () => Promise<string | null>;

let provider: TokenProvider | null = null;

export function setAuth0TokenProvider(fn: TokenProvider | null): void {
  provider = fn;
}

export async function getAuth0AccessToken(): Promise<string | null> {
  if (!provider) return null;
  try {
    return await provider();
  } catch {
    return null;
  }
}

/**
 * Switch the active tenant for a multi-tenant user.
 *
 * Auth0 claim injection is server-side (Post-Login Action), so the
 * authoritative switch is updating `app_metadata.active_tenant_id` (or
 * re-login with `organization_id` for Organizations). This records the
 * desired tenant locally and forces a silent token refresh so the new
 * `https://studentcrm/tenant_id` claim is picked up as soon as the
 * server-side value changes.
 */
export async function switchTenant(tenantId: string): Promise<void> {
  try {
    localStorage.setItem(ACTIVE_TENANT_KEY, tenantId);
  } catch { /* ignore */ }
  await getAuth0AccessToken();
}

export function getActiveTenantId(): string | null {
  try {
    return localStorage.getItem(ACTIVE_TENANT_KEY);
  } catch {
    return null;
  }
}
