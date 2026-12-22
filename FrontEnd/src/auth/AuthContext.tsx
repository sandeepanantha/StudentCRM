import React, { createContext, useCallback, useContext, useMemo, useState } from 'react';
import { ApiError, getStoredUser, setStoredUser, setToken } from '../api/client';
import { authApi } from '../api/endpoints';
import type { AuthResponse, LoginRequest, RegisterRequest, UserResponse } from '../api/types';

interface AuthState {
  user: UserResponse | null;
  loading: boolean;
  login: (body: LoginRequest) => Promise<void>;
  register: (body: RegisterRequest) => Promise<void>;
  logout: () => void;
  refreshMe: () => Promise<void>;
}

const AuthContext = createContext<AuthState | null>(null);

function applyAuthResponse(data: AuthResponse): void {
  setToken(data.token);
  setStoredUser(data.user);
}

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<UserResponse | null>(() => getStoredUser<UserResponse>());
  const [loading, setLoading] = useState(false);

  const login = useCallback(async (body: LoginRequest) => {
    setLoading(true);
    try {
      const data = await authApi.login(body);
      applyAuthResponse(data);
      setUser(data.user);
    } finally { setLoading(false); }
  }, []);

  const register = useCallback(async (body: RegisterRequest) => {
    setLoading(true);
    try {
      const data = await authApi.register(body);
      applyAuthResponse(data);
      setUser(data.user);
    } finally { setLoading(false); }
  }, []);

  const logout = useCallback(() => {
    setToken(null);
    setStoredUser(null);
    setUser(null);
  }, []);

  const refreshMe = useCallback(async () => {
    try {
      const me = await authApi.me();
      setStoredUser(me);
      setUser(me);
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) logout();
      throw err;
    }
  }, [logout]);

  const value = useMemo<AuthState>(() => ({ user, loading, login, register, logout, refreshMe }), [user, loading, login, register, logout, refreshMe]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
