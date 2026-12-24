import React, { createContext, useContext } from 'react';
import { useAuth0 } from '@auth0/auth0-react';
import { getAuth0Config, setAuth0TokenProvider, switchTenant as switchTenantLocal } from '../api/auth0Api';

export interface Auth0Session {
  isAuthenticated: boolean;
  isLoading: boolean;
  /** Raw Auth0 user profile (claims include https://studentcrm/tenant_id). */
  user: Record<string, unknown> | null;
  loginWithRedirect: () => Promise<void>;
  logout: () => Promise<void>;
  getAccessTokenSilently: () => Promise<string | null>;
  switchTenant: (tenantId: string) => Promise<void>;
}

const Auth0SessionContext = createContext<Auth0Session | null>(null);

export function useAuth0Session(): Auth0Session | null {
  return useContext(Auth0SessionContext);
}

/**
 * Bridges @auth0/auth0-react into the app's own AuthContext. Mounted only
 * when Auth0 is configured (see main.tsx); when it is absent, useAuth0Session
 * returns null and AuthContext falls back to local auth.
 */
export function Auth0SessionBridge({ children }: { children: React.ReactNode }) {
  const auth0 = useAuth0();
  const config = getAuth0Config();

  React.useEffect(() => {
    setAuth0TokenProvider(async () => {
      try {
        const token = await auth0.getAccessTokenSilently(
          config?.audience ? { authorizationParams: { audience: config.audience } } : undefined,
        );
        return token ?? null;
      } catch {
        return null;
      }
    });
    return () => setAuth0TokenProvider(null);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [auth0, config?.audience]);

  const value: Auth0Session = {
    isAuthenticated: auth0.isAuthenticated,
    isLoading: auth0.isLoading,
    user: (auth0.user ?? null) as Record<string, unknown> | null,
    loginWithRedirect: () => auth0.loginWithRedirect(),
    logout: async () => {
      await auth0.logout({ logoutParams: { returnTo: window.location.origin } });
    },
    getAccessTokenSilently: async () => (await auth0.getAccessTokenSilently()) ?? null,
    switchTenant: switchTenantLocal,
  };

  return <Auth0SessionContext.Provider value={value}>{children}</Auth0SessionContext.Provider>;
}
