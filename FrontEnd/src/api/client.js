export class ApiError extends Error {
    constructor(status, message) {
        super(message);
        Object.defineProperty(this, "status", {
            enumerable: true,
            configurable: true,
            writable: true,
            value: void 0
        });
        this.status = status;
    }
}
export const TOKEN_KEY = 'studentcrm.token';
export const USER_KEY = 'studentcrm.user';
export function getToken() {
    try {
        return localStorage.getItem(TOKEN_KEY);
    }
    catch {
        return null;
    }
}
export function setToken(token) {
    try {
        if (token)
            localStorage.setItem(TOKEN_KEY, token);
        else
            localStorage.removeItem(TOKEN_KEY);
    }
    catch { /* ignore */ }
}
export function getStoredUser() {
    try {
        const raw = localStorage.getItem(USER_KEY);
        return raw ? JSON.parse(raw) : null;
    }
    catch {
        return null;
    }
}
export function setStoredUser(user) {
    try {
        if (user)
            localStorage.setItem(USER_KEY, JSON.stringify(user));
        else
            localStorage.removeItem(USER_KEY);
    }
    catch { /* ignore */ }
}
const BASE_URL = import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, '') ?? '';
function parseErrorBody(body, status) {
    try {
        const data = JSON.parse(body);
        const msg = data.error ?? data.Error ?? data.message ?? data.Message ?? data.title;
        if (typeof msg === 'string' && msg)
            return msg;
        if (data.errors && typeof data.errors === 'object') {
            const first = Object.values(data.errors)[0];
            if (Array.isArray(first) && first[0])
                return String(first[0]);
        }
    }
    catch { /* non-JSON */ }
    return body || `Request failed with status ${status}`;
}
export async function apiRequest(path, options = {}) {
    const token = getToken();
    const headers = { ...options.headers };
    if (options.body !== undefined)
        headers['Content-Type'] = 'application/json';
    if (token)
        headers.Authorization = `Bearer ${token}`;
    const { body, ...rest } = options;
    let res;
    try {
        res = await fetch(`${BASE_URL}${path}`, {
            ...rest, headers,
            body: body !== undefined ? JSON.stringify(body) : undefined,
        });
    }
    catch (err) {
        throw new ApiError(0, err instanceof Error ? `Could not reach the API (${BASE_URL || 'dev proxy'}): ${err.message}` : 'Network error');
    }
    if (!res.ok) {
        const text = await res.text().catch(() => '');
        throw new ApiError(res.status, parseErrorBody(text, res.status));
    }
    const text = await res.text();
    if (!text)
        return undefined;
    try {
        return JSON.parse(text);
    }
    catch {
        return text;
    }
}
export async function apiRequestMessage(path, options = {}) {
    const data = await apiRequest(path, options);
    if (typeof data === 'string')
        return data;
    return data.message ?? data.Message ?? data.error ?? data.Error ?? 'Done';
}
