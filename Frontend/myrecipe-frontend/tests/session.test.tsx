// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest';
import { act, cleanup, renderHook } from '@testing-library/react';
import { AuthProvider } from '@/app/context/AuthContext';
import { useAuth } from '@/app/hooks/useAuth';
import { deleteSession, getSession, sessionKey, setSession } from '@/app/lib/session';
import { session, user } from './fixtures';

afterEach(() => {
  cleanup();
  vi.useRealTimers();
  localStorage.clear();
});

it('restores the account and token together, then clears both on logout', () => {
  const account = session();
  setSession(account);
  const { result } = renderHook(useAuth, { wrapper: AuthProvider });
  expect(result.current.user).toEqual(user);
  expect(result.current.isAuthenticated).toBe(true);
  expect(getSession()?.bearerToken).toBe(account.bearerToken);
  act(() => result.current.signOut());
  expect(result.current.user).toBeNull();
  expect(getSession()).toBeNull();
});

it('signs out exactly at token expiry without a page refresh', () => {
  vi.useFakeTimers();
  vi.setSystemTime(new Date('2026-01-01T00:00:00Z'));
  const { result } = renderHook(useAuth, { wrapper: AuthProvider });
  act(() => { result.current.signIn(session(Date.now() / 1000 + 2)); });
  act(() => vi.advanceTimersByTime(1999));
  expect(result.current.isAuthenticated).toBe(true);
  act(() => vi.advanceTimersByTime(1));
  expect(result.current.isAuthenticated).toBe(false);
  expect(localStorage.getItem(sessionKey)).toBeNull();
});

it('rejects an expired login without replacing the current account', () => {
  const valid = setSession(session());
  expect(setSession(session(1))).toBeNull();
  expect(getSession()).toEqual(valid);
});

it.each([
  ['invalid JSON', '{'],
  ['an unreadable token', JSON.stringify({ user, bearerToken: 'test.!.fixture' })],
  ['a missing expiry', JSON.stringify({ user, bearerToken: 'test.e30.fixture' })],
  ['a missing user', JSON.stringify({ bearerToken: session().bearerToken })],
  ['an expired token', JSON.stringify(session(1))],
])('discards stored sessions with %s', (_, stored) => {
  localStorage.setItem(sessionKey, stored);
  expect(getSession()).toBeNull();
  expect(localStorage.getItem(sessionKey)).toBeNull();
});

it('picks up sign-in and sign-out from another tab', () => {
  const { result } = renderHook(useAuth, { wrapper: AuthProvider });
  setSession(session());
  act(() => { window.dispatchEvent(new StorageEvent('storage', { key: sessionKey })); });
  expect(result.current.user).toEqual(user);
  deleteSession();
  act(() => { window.dispatchEvent(new StorageEvent('storage', { key: sessionKey })); });
  expect(result.current.isAuthenticated).toBe(false);
});

it('finishes loading as a guest when the browser blocks storage', () => {
  vi.spyOn(Storage.prototype, 'getItem').mockImplementation(() => { throw new Error('Blocked'); });
  const { result } = renderHook(useAuth, { wrapper: AuthProvider });
  expect(result.current.isLoading).toBe(false);
  expect(result.current.user).toBeNull();
});
