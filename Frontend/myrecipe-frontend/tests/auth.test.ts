import { describe, expect, it, vi } from 'vitest';
import { redirect } from 'next/navigation';
import { signIn, signUp } from '@/app/actions/auth';
import { mockFetch, user } from './fixtures';

vi.mock('next/navigation', () => ({
  redirect: vi.fn(() => { throw new Error('Redirected'); }),
}));

function form(fields: Record<string, string>) {
  const data = new FormData();
  for (const [name, value] of Object.entries(fields)) data.set(name, value);
  return data;
}

const credentials = { email: ' cook@example.test ', password: ' test only ' };
const registration = { ...credentials, name: ' Test Cook ', confirmPassword: credentials.password };

describe('sign-in', () => {
  it('rejects blank emails and empty passwords before sending a request', async () => {
    const fetch = mockFetch();
    for (const empty of [{ email: '  ' }, { password: '' }]) {
      expect(await signIn(form({ ...credentials, ...empty }))).toHaveProperty('error');
    }
    expect(fetch).not.toHaveBeenCalled();
  });

  it('trims the email, preserves the password and returns only session fields', async () => {
    const fetch = mockFetch().mockResolvedValue(Response.json({
      user: { ...user, extra: 'ignored' }, bearerToken: 'example', extra: 'ignored',
    }));
    expect(await signIn(form(credentials))).toEqual({ user, bearerToken: 'example' });
    expect(fetch).toHaveBeenCalledWith('https://api.example.test/api/auth/login', expect.objectContaining({
      method: 'POST',
      body: JSON.stringify({ email: user.email, password: credentials.password }),
    }));
  });

  it.each([
    ['missing user', { bearerToken: 'example' }],
    ['empty token', { user, bearerToken: '  ' }],
    ['invalid user ID', { user: { ...user, userId: '7' }, bearerToken: 'example' }],
  ])('rejects a successful login response with %s', async (_, payload) => {
    mockFetch().mockResolvedValue(Response.json(payload));
    expect(await signIn(form(credentials))).toEqual({ error: 'Invalid authentication response.' });
  });

  it('gives different feedback for rejected credentials and connection failures', async () => {
    mockFetch()
      .mockResolvedValueOnce(new Response(null, { status: 401 }))
      .mockRejectedValueOnce(new Error('offline'));
    expect(await signIn(form(credentials))).toEqual({ error: expect.stringContaining('Check your details') });
    expect(await signIn(form(credentials))).toEqual({ error: expect.stringContaining('connect') });
  });
});

describe('registration', () => {
  it('requires a name and matching passwords before contacting the API', async () => {
    const fetch = mockFetch();
    for (const invalid of [{ name: ' ' }, { confirmPassword: 'different' }]) {
      const result = await signUp({ error: null }, form({ ...registration, ...invalid }));
      expect(result.error).toBeTruthy();
    }
    expect(fetch).not.toHaveBeenCalled();
  });

  it('submits only the account fields and redirects to login after success', async () => {
    const fetch = mockFetch().mockResolvedValue(new Response(null, { status: 201 }));
    await expect(signUp({ error: null }, form(registration))).rejects.toThrow('Redirected');
    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe('https://api.example.test/api/auth/register');
    expect(options?.method).toBe('POST');
    expect(JSON.parse(String(options?.body))).toEqual({
      name: user.name, email: user.email, password: credentials.password,
    });
    expect(redirect).toHaveBeenCalledWith('/login');
  });

  it('keeps the user on the form if registration fails', async () => {
    mockFetch().mockResolvedValue(new Response(null, { status: 409 }));
    const result = await signUp({ error: null }, form(registration));
    expect(result.error).toBeTruthy();
    expect(redirect).not.toHaveBeenCalled();
  });
});
