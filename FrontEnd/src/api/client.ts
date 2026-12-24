import type { MessageResponse } from './types';
import { getAuth0AccessToken } from './auth0Api';

export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) { super(message); this.status = status; }
}

export const TOKEN_KEY = 'studentcrm.token';
export const USER_KEY = 'studentcrm.user';

export function getToken(): string | null {
  try { return localStorage.getItem(TOKEN_KEY); } catch { return null; }
}
export function setToken(token: string | null): void {
  try { if (token) localStorage.setItem(TOKEN_KEY, token); else localStorage.removeItem(TOKEN_KEY); } catch { /* ignore */ }
}
export function getStoredUser<T>(): T | null {
  try { const raw = localStorage.getItem(USER_KEY); return raw ? (JSON.parse(raw) as T) : null; } catch { return null; }
}
export function setStoredUser<T>(user: T | null): void {
  try { if (user) localStorage.setItem(USER_KEY, JSON.stringify(user)); else localStorage.removeItem(USER_KEY); } catch { /* ignore */ }
}

const BASE_URL = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '') ?? '';

function parseErrorBody(body: string, status: number): string {
  try {
    const data = JSON.parse(body) as Record<string, unknown>;
    const msg = data.error ?? data.Error ?? data.message ?? data.Message ?? data.title;
    if (typeof msg === 'string' && msg) return msg;
    if (data.errors && typeof data.errors === 'object') {
      const first = Object.values(data.errors)[0];
      if (Array.isArray(first) && first[0]) return String(first[0]);
    }
  } catch { /* non-JSON */ }
  return body || `Request failed with status ${status}`;
}

export interface ApiOptions extends Omit<RequestInit, 'body'> { body?: unknown }

export async function apiRequest<T>(path: string, options: ApiOptions = {}): Promise<T> {
  // Auth0 access token takes precedence (tenant_id claim is injected by the
  // Post-Login Action); fall back to the locally stored token for local auth.
  const token = (await getAuth0AccessToken()) ?? getToken();
  const headers: Record<string, string> = { ...(options.headers as Record<string, string> | undefined) };
  if (options.body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;
  const { body, ...rest } = options;
  let res: Response;
  try {
    res = await fetch(`${BASE_URL}${path}`, {
      ...rest, headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch (err) {
    throw new ApiError(0, err instanceof Error ? `Could not reach the API (${BASE_URL || 'dev proxy'}): ${err.message}` : 'Network error');
  }
  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new ApiError(res.status, parseErrorBody(text, res.status));
  }
  const text = await res.text();
  if (!text) return undefined as T;
  try { return JSON.parse(text) as T; } catch { return text as unknown as T; }
}

export async function apiRequestMessage(path: string, options: ApiOptions = {}): Promise<string> {
  const data = await apiRequest<MessageResponse | string>(path, options);
  if (typeof data === 'string') return data;
  return data.message ?? data.Message ?? data.error ?? data.Error ?? 'Done';
}
