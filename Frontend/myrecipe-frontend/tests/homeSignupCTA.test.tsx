// @vitest-environment jsdom
import { afterEach, expect, it } from 'vitest';
import { cleanup, render, screen } from '@testing-library/react';
import { AuthProvider } from '@/app/context/AuthContext';
import HomeSignupCTA from '@/app/components/HomeSignupCTA';
import { useAuth } from '@/app/hooks/useAuth';
import { setSession } from '@/app/lib/session';
import { session } from './fixtures';

function AuthState() {
  const { isAuthenticated, isLoading } = useAuth();
  return <p>{isLoading ? 'Loading auth' : isAuthenticated ? 'Signed in' : 'Signed out'}</p>;
}

afterEach(() => {
  cleanup();
  localStorage.clear();
});

it('shows the account prompt to signed-out visitors', async () => {
  render(
    <AuthProvider>
      <HomeSignupCTA />
    </AuthProvider>,
  );

  const signupLink = await screen.findByRole('link', { name: 'Create my free account' });
  expect(signupLink.getAttribute('href')).toBe('/signup');
});

it('hides the account prompt from signed-in users', async () => {
  setSession(session());
  render(
    <AuthProvider>
      <>
        <HomeSignupCTA />
        <AuthState />
      </>
    </AuthProvider>,
  );

  expect(await screen.findByText('Signed in')).toBeTruthy();
  expect(screen.queryByRole('link', { name: 'Create my free account' })).toBeNull();
});
