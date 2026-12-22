// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AuthProvider } from '@/app/context/AuthContext';
import { setSession } from '@/app/lib/session';
import Me from '@/app/me/page';
import MeClient from '@/app/me/MeClient';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal, mockFetch, session } from './fixtures';

// The empty state imports a static .webp, which Next normally transforms at build time.
vi.mock('next/image', () => ({ default: () => null }));
vi.mock('next/navigation', () => ({
  redirect: (url: string) => { throw new Error(`Redirect: ${url}`); },
}));

const recipes = mapRecipes([meal(4, 'Pie'), meal(5, 'Soup')]);
const account = session();

function renderCookbook() {
  return render(<AuthProvider><Me /></AuthProvider>);
}

beforeEach(() => {
  setSession(account);
});

it('shows the signed-in user profile above the cookbook', async () => {
  mockFetch().mockResolvedValue(Response.json({ recipes: [], unavailableCount: 0 }));
  render(<AuthProvider><MeClient initialTab="favourites" /></AuthProvider>);

  expect(await screen.findByRole('img', { name: 'Default profile icon' })).toBeTruthy();
  expect(screen.getByText(account.user.name)).toBeTruthy();
  expect(screen.getByRole('heading', { name: 'My cookbook' })).toBeTruthy();
});

afterEach(() => {
  cleanup();
  localStorage.clear();
});

it('redirects guests after restoring the session without fetching a cookbook', () => {
  localStorage.clear();
  const fetch = mockFetch();
  expect(renderCookbook).toThrow('Redirect: /login');
  expect(fetch).not.toHaveBeenCalled();
});

it('loads the signed-in cookbook and shows available cards alongside a partial failure notice', async () => {
  const fetch = mockFetch().mockResolvedValue(Response.json({ recipes, unavailableCount: 1 }));
  renderCookbook();
  expect(screen.getByRole('status').textContent).toMatch(/Loading your favourites/);
  expect((await screen.findByRole('link', { name: 'View recipe for Pie' })).getAttribute('href'))
    .toBe('/recipes/4');
  expect(screen.getByRole('status').textContent).toMatch(/unavailable/);
  expect(fetch).toHaveBeenCalledWith('/api/favourites?userId=7', expect.objectContaining({
    headers: { Authorization: `Bearer ${account.bearerToken}` }, cache: 'no-store',
  }));
});

it('distinguishes an unavailable collection from a user who has never saved a recipe', async () => {
  mockFetch().mockResolvedValue(Response.json({ recipes: [], unavailableCount: 2 }));
  renderCookbook();
  expect(await screen.findByText(/Some saved recipes/)).toBeTruthy();
  expect(screen.queryByText('No favourites yet')).toBeNull();
});

it('lets the user retry a failed load and browse recipes from the empty state', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch()
    .mockResolvedValueOnce(new Response(null, { status: 502 }))
    .mockResolvedValueOnce(Response.json({ recipes: [], unavailableCount: 0 }));
  renderCookbook();
  await user.click(await screen.findByRole('button', { name: 'Try again' }));
  expect(await screen.findByText('No favourites yet')).toBeTruthy();
  expect(screen.getByRole('link', { name: 'Explore recipes' }).getAttribute('href')).toBe('/recipes');
  expect(screen.queryByRole('alert')).toBeNull();
  expect(fetch).toHaveBeenCalledTimes(2);
});

it('offers a login link when the API rejects the session', async () => {
  mockFetch().mockResolvedValue(new Response(null, { status: 401 }));
  renderCookbook();
  expect((await screen.findByRole('link', { name: 'log in again' })).getAttribute('href')).toBe('/login');
  expect(screen.queryByRole('button', { name: 'Try again' })).toBeNull();
});

it('shows the ownership message on a forbidden request', async () => {
  mockFetch().mockResolvedValue(new Response(null, { status: 403 }));
  renderCookbook();
  expect((await screen.findByRole('alert')).textContent).toMatch(/your own favourites/);
});

it('keeps a card after a failed removal and removes only that card on retry', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch()
    .mockResolvedValueOnce(Response.json({ recipes, unavailableCount: 0 }))
    .mockResolvedValueOnce(new Response(null, { status: 500 }))
    .mockResolvedValueOnce(new Response(null, { status: 204 }));
  renderCookbook();
  const remove = await screen.findByRole('button', { name: 'Remove Pie from favourites' });
  await user.click(remove);
  expect((await screen.findByRole('alert')).textContent).toMatch(/remove Pie/);
  expect(screen.getByRole('link', { name: /View recipe for Pie/ })).toBeTruthy();
  await user.click(remove);
  await waitFor(() => expect(screen.queryByRole('link', { name: /View recipe for Pie/ })).toBeNull());
  expect(screen.getByRole('link', { name: /View recipe for Soup/ })).toBeTruthy();
  expect(fetch).toHaveBeenLastCalledWith('/api/favourites?recipeId=4', {
    method: 'DELETE', headers: { Authorization: `Bearer ${account.bearerToken}` },
  });
});

it('aborts the pending request on tab change and keeps focus on the selected tab', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch().mockImplementation((_url, options) =>
    new Promise<Response>((_resolve, reject) => {
      options?.signal?.addEventListener('abort', () => reject(new Error('Aborted')), { once: true });
    }),
  );
  renderCookbook();
  const signal = fetch.mock.calls[0][1]?.signal;
  const favourites = screen.getByRole('tab', { name: 'Favourites', selected: true });
  favourites.focus();
  await user.keyboard('{ArrowRight}');
  expect(signal?.aborted).toBe(true);
  expect(document.activeElement).toBe(screen.getByRole('tab', { name: 'My recipes', selected: true }));
  expect(screen.getByRole('tabpanel').getAttribute('aria-labelledby')).toBe(document.activeElement?.id);
  await user.keyboard('{Home}');
  expect(document.activeElement).toBe(favourites);
  expect(fetch).toHaveBeenCalledTimes(2);
});
