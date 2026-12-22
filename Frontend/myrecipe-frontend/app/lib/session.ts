import type { AuthResponse } from '@/app/types/auth';

// Keep credentials and profile together so other tabs never read a partial update.
export const sessionKey = 'myRecipe.session';

interface Session extends AuthResponse {
  expiresAt: number;
}

// Only use the JWT expiry for the UI. ASP.NET validates the token on requests.
function getExpiry(token: string): number {
  const parts = token.split('.');
  if (parts.length !== 3 || parts.some((part) => !part)) return 0;

  try {
    const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const { exp } = JSON.parse(atob(payload));
    return Number.isFinite(exp) ? exp * 1000 : 0;
  } catch {
    return 0;
  }
}

export function deleteSession() {
  localStorage.removeItem(sessionKey);
}

export function setSession(response: AuthResponse): Session | null {
  const expiresAt = getExpiry(response.bearerToken);
  if (expiresAt <= Date.now()) return null;

  localStorage.setItem(sessionKey, JSON.stringify(response));
  return { ...response, expiresAt };
}

export function getSession(): Session | null {
  const stored = localStorage.getItem(sessionKey);
  if (stored === null) return null;

  try {
    const { bearerToken, user } = JSON.parse(stored);
    const expiresAt = getExpiry(bearerToken);
    if (
      expiresAt > Date.now() &&
      Number.isInteger(user?.userId) &&
      typeof user.name === 'string' &&
      typeof user.email === 'string'
    ) {
      return { user, bearerToken, expiresAt };
    }
  } catch {
    // Discard unreadable local data.
  }

  deleteSession();
  return null;
}
