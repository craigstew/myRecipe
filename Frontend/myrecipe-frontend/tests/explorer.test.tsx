// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AuthProvider } from '@/app/context/AuthContext';
import RecipeExplorer from '@/app/recipes/RecipeExplorer';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal } from './fixtures';

vi.mock('next/navigation', () => ({
  useSearchParams: () => new URLSearchParams(window.location.search),
  useRouter: () => ({ push: vi.fn() }),
}));

const recipes = mapRecipes(Array.from({ length: 26 }, (_, index) => ({
  ...meal(index, `Soup ${String(index).padStart(2, '0')}`),
  strArea: index % 2 === 0 ? 'Thai' : 'Italian',
})));

function openExplorer(query: string) {
  window.history.replaceState(null, '', `/recipes?${query}`);
  return render(<RecipeExplorer recipes={recipes} />, { wrapper: AuthProvider });
}

afterEach(() => {
  cleanup();
  window.history.replaceState(null, '', '/');
});

it('restores a shared link with query, cuisine, sort and page applied', () => {
  openExplorer('q=soup&cuisine=Thai&sort=desc&page=2');
  expect(screen.getByRole<HTMLInputElement>('searchbox').value).toBe('soup');
  expect(screen.getByRole('status').textContent).toBe('Showing 13 of 13');
  const links = screen.getAllByRole('link');
  expect(links[0].getAttribute('href')).toBe('/recipes/24');
  expect(links[12].getAttribute('href')).toBe('/recipes/0');
  expect(screen.queryByRole('button', { name: 'Show More' })).toBeNull();
});

it('appends the last page while retaining the current filters', async () => {
  const user = userEvent.setup();
  const view = openExplorer('cuisine=Italian&sort=desc');
  expect(screen.getByRole('status').textContent).toBe('Showing 12 of 13');
  await user.click(screen.getByRole('button', { name: 'Show More' }));
  expect(Object.fromEntries(new URLSearchParams(location.search))).toEqual({
    cuisine: 'Italian', sort: 'desc', page: '2',
  });
  // Next normally re-renders subscribers when the browser history changes.
  view.rerender(<RecipeExplorer recipes={recipes} />);
  expect(screen.getAllByRole('link')).toHaveLength(13);
  expect(screen.queryByRole('button', { name: 'Show More' })).toBeNull();
});

it('resets pagination when changing cuisine and preserves the search term', async () => {
  const user = userEvent.setup();
  openExplorer('q=soup&page=2');
  await user.selectOptions(screen.getByRole('combobox', { name: 'Cuisine' }), 'Thai');
  expect(Object.fromEntries(new URLSearchParams(location.search))).toEqual({ q: 'soup', cuisine: 'Thai' });
});

it('recovers from a search with no results by clearing all filters', async () => {
  const user = userEvent.setup();
  openExplorer('q=missing&cuisine=Thai&page=2&sort=desc');
  expect(screen.getByText(/No recipes found/)).toBeTruthy();
  await user.click(screen.getByRole('button', { name: 'Clear filters' }));
  expect(location.search).toBe('');
  expect(screen.getByRole<HTMLInputElement>('searchbox').value).toBe('');
  expect(screen.getByRole('status').textContent).toBe('Showing 12 of 26');
});
