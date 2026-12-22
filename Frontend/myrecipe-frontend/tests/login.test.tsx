// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import LoginForm from '@/app/components/LoginForm';
import SiteHeader from '@/app/components/SiteHeader';
import { AuthProvider } from '@/app/context/AuthContext';
import { getSession } from '@/app/lib/session';
import { mockFetch, session } from './fixtures';

const replace = vi.hoisted(() => vi.fn());
const pathname = vi.hoisted(() => vi.fn(() => '/login'));
vi.mock('next/navigation', () => ({
  useRouter: () => ({ replace }),
  usePathname: () => pathname(),
}));

afterEach(() => {
  cleanup();
  localStorage.clear();
  pathname.mockReturnValue('/login');
});

async function submitLogin() {
  const user = userEvent.setup();
  render(
    <AuthProvider>
      <SiteHeader />
      <LoginForm />
    </AuthProvider>,
  );
  await user.type(screen.getByLabelText('Email address'), 'cook@example.test');
  await user.type(screen.getByLabelText('Password'), 'example-password');
  await user.click(screen.getByRole('button', { name: 'Log in' }));
  return user;
}

it('updates the header after login and clears the session and navigation on logout', async () => {
  pathname.mockReturnValue('/me');
  const account = session();
  mockFetch().mockResolvedValue(Response.json(account));
  const user = await submitLogin();
  const profile = await screen.findByRole('link', { name: 'Profile' });
  expect(profile.getAttribute('href')).toBe('/me');
  expect(profile.getAttribute('aria-current')).toBe('page');
  expect(getSession()?.user).toEqual(account.user);
  expect(replace).toHaveBeenCalledWith('/');

  await user.click(screen.getByRole('button', { name: 'Open navigation menu' }));
  await user.click(screen.getByRole('button', { name: 'Log out' }));
  expect(getSession()).toBeNull();
  expect(screen.queryByRole('link', { name: 'Profile' })).toBeNull();
  expect(screen.getByRole('button', { name: 'Open navigation menu' }).getAttribute('aria-expanded')).toBe('false');
  expect(replace).toHaveBeenLastCalledWith('/login');
});

it('keeps login available after a rejected password', async () => {
  mockFetch().mockResolvedValue(new Response(null, { status: 401 }));
  await submitLogin();
  expect((await screen.findByRole('status')).textContent).toMatch(/Check your details/);
  expect(screen.getByRole<HTMLButtonElement>('button', { name: 'Log in' }).disabled).toBe(false);
  expect(getSession()).toBeNull();
  expect(replace).not.toHaveBeenCalled();
});

it('does not navigate when the API returns an already expired session', async () => {
  mockFetch().mockResolvedValue(Response.json(session(1)));
  await submitLogin();
  expect((await screen.findByRole('status')).textContent).toMatch(/session is invalid/);
  expect(getSession()).toBeNull();
  expect(replace).not.toHaveBeenCalled();
});

it('explains blocked browser storage if the session cannot be saved', async () => {
  vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => { throw new Error('Blocked'); });
  mockFetch().mockResolvedValue(Response.json(session()));
  await submitLogin();
  expect((await screen.findByRole('status')).textContent).toMatch(/Allow site storage/);
  expect(replace).not.toHaveBeenCalled();
});
