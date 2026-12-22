import { vi } from 'vitest';

export function mockFetch() {
  const request = vi.fn<typeof fetch>().mockRejectedValue(new Error('Unexpected request'));
  vi.stubGlobal('fetch', request);
  return request;
}

export function meal(id: number, title = `Recipe ${id}`) {
  return { idMeal: String(id), strMeal: title, strMealThumb: `/meals/${id}.jpg` };
}

export const user = { userId: 7, name: 'Test Cook', email: 'cook@example.test' };

// Only the expiry field is read by the client. No real signing key or account is used.
export function session(exp = Math.floor(Date.now() / 1000) + 3600) {
  const payload = Buffer.from(JSON.stringify({ exp })).toString('base64url');
  return { user, bearerToken: `test.${payload}.fixture` };
}
