import React, { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { ApiError, getStoredUser, setStoredUser, setToken } from '../api/client';
import { authApi } from '../api/endpoints';
import { ROLES_CLAIM, TENANT_ID_CLAIM } from '../api/auth0Api';
import type { AuthResponse, LoginRequest, RegisterRequest, UserResponse } from '../api/types';
import { useAuth0Session } from './Auth0Session';

interface AuthState {
  user: UserResponse | null;
  loading: boolean;
  /** True when Auth0 session or local login has authenticated the user. */
  isAuthenticated: boolean;
  /** Active tenant from the https://studentcrm/tenant_id claim (Auth0 only). */
  tenantId: string | null;
  login: (body: LoginRequest) => Promise<void>;
  register: (body: RegisterRequest) => Promise<void>;
  logout: () => void;
  refreshMe: () => Promise<void>;
  switchTenant: (tenantId: string) => Promise<void>;
}

const AuthContext = createContext<AuthState | null>(null);

function applyAuthResponse(data: AuthResponse): void {
  setToken(data.token);
  setStoredUser(data.user);
}

function userFromAuth0Claims(user: Record<string, unknown>): UserResponse {
  const roles = user[ROLES_CLAIM];
  return {
    id: 0,
    username: String(user.name ?? user.email ?? ''),
    email: String(user.email ?? ''),
    firstName: String(user.given_name ?? user.name ?? ''),
    lastName: String(user.family_name ?? ''),
    role: Array.isArray(roles) && roles.length > 0 ? String(roles[0]) : 'TenantMember',
    isActive: true,
    createdAt: '',
  };
}

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const session = useAuth0Session();
  const [user, setUser] = useState<UserResponse | null>(() => getStoredUser<UserResponse>());
  const [loading, setLoading] = useState(false);

  // Auth0 mode: mirror the ID token claims into local state so existing
  // consumers (RequireAuth, pages) keep working unchanged.
  useEffect(() => {
    if (!session?.user) return;
    const claims = session.user;
    const tenantId = claims[TENANT_ID_CLAIM];
    if (typeof tenantId === 'string' && tenantId) {
      setUser(userFromAuth0Claims(claims));
    }
  }, [session?.user]);

  const login = useCallback(async (body: LoginRequest) => {
    if (session) {
      await session.loginWithRedirect();
      return;
    }
    setLoading(true);
    try {
      const data = await authApi.login(body);
      applyAuthResponse(data);
      setUser(data.user);
    } finally { setLoading(false); }
  }, [session]);

  const register = useCallback(async (body: RegisterRequest) => {
    if (session) {
      await session.loginWithRedirect();
      return;
    }
    setLoading(true);
    try {
      const data = await authApi.register(body);
      applyAuthResponse(data);
      setUser(data.user);
    } finally { setLoading(false); }
  }, [session]);

  const logout = useCallback(() => {
    setToken(null);
    setStoredUser(null);
    setUser(null);
    if (session) void session.logout();
  }, [session]);

  const refreshMe = useCallback(async () => {
    if (session) return;
    try {
      const me = await authApi.me();
      setStoredUser(me);
      setUser(me);
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) logout();
      throw err;
    }
  }, [logout, session]);

  const switchTenant = useCallback(async (tenantId: string) => {
    if (session) await session.switchTenant(tenantId);
  }, [session]);

  const tenantId = session?.user ? (session.user[TENANT_ID_CLAIM] as string | undefined) ?? null : null;
  const isAuthenticated = Boolean(session?.isAuthenticated || user);

  const value = useMemo<AuthState>(
    () => ({ user, loading, isAuthenticated, tenantId, login, register, logout, refreshMe, switchTenant }),
    [user, loading, isAuthenticated, tenantId, login, register, logout, refreshMe, switchTenant],
  );
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
