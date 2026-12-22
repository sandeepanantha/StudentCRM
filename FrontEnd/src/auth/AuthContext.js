import { jsx as _jsx } from "react/jsx-runtime";
import { createContext, useCallback, useContext, useMemo, useState } from 'react';
import { ApiError, getStoredUser, setStoredUser, setToken } from '../api/client';
import { authApi } from '../api/endpoints';
const AuthContext = createContext(null);
function applyAuthResponse(data) {
    setToken(data.token);
    setStoredUser(data.user);
}
export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => getStoredUser());
    const [loading, setLoading] = useState(false);
    const login = useCallback(async (body) => {
        setLoading(true);
        try {
            const data = await authApi.login(body);
            applyAuthResponse(data);
            setUser(data.user);
        }
        finally {
            setLoading(false);
        }
    }, []);
    const register = useCallback(async (body) => {
        setLoading(true);
        try {
            const data = await authApi.register(body);
            applyAuthResponse(data);
            setUser(data.user);
        }
        finally {
            setLoading(false);
        }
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
        }
        catch (err) {
            if (err instanceof ApiError && err.status === 401)
                logout();
            throw err;
        }
    }, [logout]);
    const value = useMemo(() => ({ user, loading, login, register, logout, refreshMe }), [user, loading, login, register, logout, refreshMe]);
    return _jsx(AuthContext.Provider, { value: value, children: children });
}
export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx)
        throw new Error('useAuth must be used within AuthProvider');
    return ctx;
}
