// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AuthProvider } from '@/app/context/AuthContext';
import { setSession } from '@/app/lib/session';
import RecipeGrid from '@/app/recipes/RecipeGrid';
import RecipeFavouriteButton from '@/app/recipes/RecipeFavouriteButton';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal, mockFetch, session } from './fixtures';

const push = vi.hoisted(() => vi.fn());
vi.mock('next/navigation', () => ({ useRouter: () => ({ push }) }));

const recipes = mapRecipes([meal(4, 'Pie'), meal(5, 'Soup')]);

afterEach(() => {
  cleanup();
  localStorage.clear();
});

it('sends guests to login before requesting or changing favourites', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch();
  render(<RecipeGrid recipes={recipes} pending={false} />);
  await user.click(screen.getByRole('button', { name: /Add to favourites.*Pie/ }));
  expect(push).toHaveBeenCalledWith('/login');
  expect(fetch).not.toHaveBeenCalled();
});

it('prevents a stale page from saving under another account', async () => {
  const user = userEvent.setup();
  setSession(session());
  const fetch = mockFetch();
  render(<RecipeGrid recipes={recipes} pending={false} userId={88} />);
  await user.click(screen.getByRole('button', { name: /Add to favourites.*Pie/ }));
  expect(fetch).not.toHaveBeenCalled();
  expect(push).toHaveBeenCalledWith('/login');
});

it('disables existing favourites and prevents duplicate requests during a save', async () => {
  const user = userEvent.setup();
  const account = session();
  setSession(account);
  let finishSave: (response: Response) => void;
  const pending = new Promise<Response>(resolve => { finishSave = resolve; });
  const fetch = mockFetch()
    .mockResolvedValueOnce(Response.json(['4']))
    .mockReturnValueOnce(pending);
  render(<RecipeGrid recipes={recipes} pending={false} userId={account.user.userId} />);

  const saved = await screen.findByRole<HTMLButtonElement>('button', { name: /Saved to favourites.*Pie/ });
  expect(saved.disabled).toBe(true);
  const add = screen.getByRole<HTMLButtonElement>('button', { name: /Add to favourites.*Soup/ });
  await user.dblClick(add);
  expect(add.disabled).toBe(true);
  expect(add.getAttribute('aria-busy')).toBe('true');
  expect(fetch).toHaveBeenCalledTimes(2);
  expect(fetch).toHaveBeenLastCalledWith('/api/favourites?recipeId=5', {
    method: 'POST', headers: { Authorization: `Bearer ${account.bearerToken}` },
  });

  finishSave!(new Response(null, { status: 204 }));
  expect(await screen.findByRole('button', { name: /Saved to favourites.*Soup/ })).toBe(add);
  expect(add.disabled).toBe(true);
  expect(add.getAttribute('aria-busy')).toBe('false');
});

it('allows a retry after a failed save even if loading saved IDs failed', async () => {
  const user = userEvent.setup();
  setSession(session());
  mockFetch()
    .mockRejectedValueOnce(new Error('offline'))
    .mockResolvedValueOnce(new Response(null, { status: 500 }))
    .mockResolvedValueOnce(new Response(null, { status: 204 }));
  render(<RecipeGrid recipes={recipes} pending={false} userId={7} />);
  const add = screen.getByRole<HTMLButtonElement>('button', { name: /Add to favourites.*Soup/ });
  await user.click(add);
  expect((await screen.findByRole('alert')).textContent).toMatch(/try again/i);
  expect(add.disabled).toBe(false);
  await user.click(add);
  expect(await screen.findByRole('button', { name: /Saved to favourites.*Soup/ })).toBeTruthy();
  expect(screen.queryByRole('alert')).toBeNull();
});

it('shows and saves a favourite on a recipe detail page', async () => {
  const user = userEvent.setup();
  const account = session();
  setSession(account);
  const fetch = mockFetch()
    .mockResolvedValueOnce(Response.json([]))
    .mockResolvedValueOnce(new Response(null, { status: 204 }))
    .mockResolvedValueOnce(new Response(null, { status: 204 }));

  render(
    <AuthProvider>
      <RecipeFavouriteButton recipeId="42" title="Fish pie" />
    </AuthProvider>,
  );

  const button = await screen.findByRole<HTMLButtonElement>('button', {
    name: 'Add to favourites — Fish pie',
  });
  await user.click(button);
  expect(fetch).toHaveBeenLastCalledWith('/api/favourites?recipeId=42', {
    method: 'POST',
    headers: { Authorization: `Bearer ${account.bearerToken}` },
  });
  expect(await screen.findByRole('button', { name: 'Remove from favourites — Fish pie' })).toBe(button);
  expect(button.disabled).toBe(false);

  await user.click(button);
  expect(fetch).toHaveBeenLastCalledWith('/api/favourites?recipeId=42', {
    method: 'DELETE',
    headers: { Authorization: `Bearer ${account.bearerToken}` },
  });
  expect(await screen.findByRole('button', { name: 'Add to favourites — Fish pie' })).toBe(button);
  expect(button.getAttribute('aria-pressed')).toBe('false');
});
