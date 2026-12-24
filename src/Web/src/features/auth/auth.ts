import { apiFetch, setAccessToken } from '../../api/client';

export type CurrentUser = { id: string; email: string; roles: string[] };

type AuthResponse = { accessToken: string; accessTokenExpiresAtUtc: string };

export async function login(email: string, password: string) {
  const result = await apiFetch<AuthResponse>('/api/v1/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
  setAccessToken(result.accessToken);
  return result;
}

export async function register(email: string, password: string) {
  const result = await apiFetch<AuthResponse>('/api/v1/auth/register', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
  setAccessToken(result.accessToken);
  return result;
}

export async function currentUser() {
  return apiFetch<CurrentUser>('/api/v1/auth/me');
}

export async function logout() {
  await apiFetch<void>('/api/v1/auth/logout', { method: 'POST' });
  setAccessToken(null);
}
