# Auth0 setup — StudentCRM (Free Tier)

Single shared schema + `TenantId` discriminator. The backend never trusts
`TenantId` from headers, routes, or request bodies — it reads
`https://studentcrm/tenant_id` from the verified access token only.

## 1. Create the API (audience)

1. Dashboard → **Applications → APIs → Create API → Auth0** (no token endpoint
   needed).
2. Note the **Identifier** (e.g. `https://studentcrm/api`) — this is the
   `audience` the frontend requests and the backend validates
   (`Auth0:Audience`).
3. **Settings → API Permissions** — add the RBAC permissions used by the
   backend policies:

   | Permission | Grants |
   |---|---|
   | `read:records` | List/read students, instructors, classes, attendance, grades |
   | `write:records` | Create/update/delete records |

   (The Post-Login Action injects these claims; define them here so they are
   discoverable in the Dashboard.)

## 2. Create the Single Page Application

1. **Applications → Create Application → Single Page Application**.
2. **Settings → Allowed Callback URLs / Web Origins**: add your frontend
   origins (e.g. `http://localhost:5173`).
3. Note the **Domain** (`<tenant>.auth0.com`) and **Client ID**.

## 3. Install the Post-Login Action

1. **Auth0 Dashboard → Actions → Create Action → Trigger: Post-Login**.
2. Paste `post-login-action.js`. No dependencies. Publish it.
3. It injects `https://studentcrm/tenant_id`, `https://studentcrm/roles`,
   `https://studentcrm/permissions` into both the ID and access tokens, and
   denies login (`api.access.deny`) when no valid tenant exists.

## 4. Give users a tenant

### Option A — Organizations (recommended for multiple tenants)

1. Create an Organization per tenant. The Organization `id` *is* the
   `tenant_id`.
2. Add users to the Organization. Log in with `organization_id` /
   `organization_name` in `loginWithRedirect` (see frontend).
3. Optionally set `user.app_metadata.tenants` for role/permission defaults:

   ```json
   { "tenants": [{ "tenant_id": "<org-id>", "roles": ["TenantAdmin"], "permissions": ["read:records", "write:records"] }] }
   ```

### Option B — `app_metadata` only (single-tenant users)

```json
{ "tenant_id": "acme", "active_tenant_id": "acme", "roles": ["TenantMember"], "permissions": ["read:records"] }
```

Multi-tenant users: set `active_tenant_id` to one entry of `tenants[]` and
switch by updating `active_tenant_id` + `getAccessTokenSilently()`.

## 5. Backend configuration

```json
{
  "Auth0": {
    "Domain": "<tenant>.auth0.com",
    "Audience": "https://studentcrm/api"
  }
}
```

`Program.cs` registers the `Auth0` JWT scheme (authority + audience) and
authorization policies (`TenantAdmin`, `TenantMember`,
`Permission:read:records`, `Permission:write:records`). With no
`Auth0:Domain` configured, the local HMAC `Bearer` scheme is used instead.

## 6. Frontend configuration

```env
VITE_AUTH0_DOMAIN=<tenant>.auth0.com
VITE_AUTH0_CLIENT_ID=<client-id>
VITE_AUTH0_AUDIENCE=https://studentcrm/api
```

## Verification checklist

1. Request without JWT / without `tenant_id` claim → 401/403.
2. Tenant A token + Tenant B record ID (read/update/delete) → filtered out /
   `SaveChanges` guard throws; spoofed `TenantId` in payload overwritten.
3. `TenantMember` blocked from `TenantAdmin`-only actions; missing
   `read:records` / `write:records` permission blocked.
