// @vitest-environment jsdom
import { afterEach, expect, it, vi } from 'vitest';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AuthProvider } from '@/app/context/AuthContext';
import RecipeExplorer from '@/app/recipes/RecipeExplorer';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal } from './fixtures';

const push = vi.hoisted(() => vi.fn());
const replace = vi.hoisted(() => vi.fn());

vi.mock('next/navigation', () => ({
  useSearchParams: () => new URLSearchParams(window.location.search),
  useRouter: () => ({ push, replace }),
}));

const recipes = mapRecipes(Array.from({ length: 26 }, (_, index) => ({
  ...meal(index, `Soup ${String(index).padStart(2, '0')}`),
  strArea: index % 2 === 0 ? 'Thai' : 'Italian',
})));
const firstPage = mapRecipes(Array.from({ length: 50 }, (_, index) => meal(index, `Recipe ${index}`)));

function openExplorer(query: string, pageRecipes = recipes, totalPages = 1) {
  window.history.replaceState(null, '', `/recipes?${query}`);
  return render(<RecipeExplorer recipes={pageRecipes} totalPages={totalPages} />, { wrapper: AuthProvider });
}

afterEach(() => {
  cleanup();
  window.history.replaceState(null, '', '/');
  vi.clearAllMocks();
});

it('restores a shared link with query, cuisine, sort and page applied', () => {
  openExplorer('q=soup&cuisine=Thai&sort=desc&page=2', recipes, 5);
  expect(screen.getByRole<HTMLInputElement>('searchbox').value).toBe('soup');
  expect(screen.getByRole('status').getAttribute('aria-label')).toBe('Showing 13 of 13 on page 2');
  const links = screen.getAllByRole('link');
  expect(links[0].getAttribute('href')).toBe('/recipes/24');
  expect(links[12].getAttribute('href')).toBe('/recipes/0');
  expect(screen.getByRole('button', { name: 'Page 2' }).getAttribute('aria-current')).toBe('page');
  expect(screen.getByRole('button', { name: 'Page 5' })).toBeTruthy();
});

it('defaults sorting to None and applies alphabetical sorting only when selected', async () => {
  const user = userEvent.setup();
  openExplorer('', [recipes[1], recipes[0]]);

  const sort = screen.getByRole<HTMLSelectElement>('combobox', { name: 'Sort by name' });
  expect(sort.value).toBe('');
  expect(sort.selectedOptions[0].textContent).toBe('Sort By');
  expect(screen.getAllByRole('link').map((link) => link.getAttribute('href')))
    .toEqual(['/recipes/1', '/recipes/0']);

  await user.selectOptions(sort, 'asc');
  expect(new URLSearchParams(location.search).get('sort')).toBe('asc');
});

it('shows all 50 recipes and requests the selected page while retaining filters', async () => {
  const user = userEvent.setup();
  const view = openExplorer('q=recipe', firstPage, 10);
  expect(screen.getByRole('status').getAttribute('aria-label')).toBe('Showing 50 of 50 on page 1');
  expect(screen.getAllByRole('link')).toHaveLength(50);
  for (const pageNumber of [1, 2, 3, 4, 5]) {
    expect(screen.getByRole('button', { name: `Page ${pageNumber}` })).toBeTruthy();
  }
  expect(screen.queryByRole('button', { name: 'Page 6' })).toBeNull();
  expect((screen.getByRole('button', { name: 'Previous page' }) as HTMLButtonElement).disabled).toBe(true);
  expect((screen.getByRole('button', { name: 'Next page' }) as HTMLButtonElement).disabled).toBe(false);
  expect((screen.getByRole('button', { name: 'First page' }) as HTMLButtonElement).disabled).toBe(true);
  expect((screen.getByRole('button', { name: 'Last page' }) as HTMLButtonElement).disabled).toBe(false);
  await user.click(screen.getByRole('button', { name: 'Next page' }));
  expect(push).toHaveBeenCalledWith('/recipes?q=recipe&page=2');
  await user.click(screen.getByRole('button', { name: 'Last page' }));
  expect(push).toHaveBeenLastCalledWith('/recipes?q=recipe&page=10');

  window.history.replaceState(null, '', '/recipes?q=recipe&page=2');
  view.rerender(<RecipeExplorer recipes={firstPage} totalPages={10} />);
  expect(screen.getByRole('button', { name: 'Page 2' }).getAttribute('aria-current')).toBe('page');
  expect((screen.getByRole('button', { name: 'Previous page' }) as HTMLButtonElement).disabled).toBe(false);
  await user.click(screen.getByRole('button', { name: 'Previous page' }));
  expect(push).toHaveBeenLastCalledWith('/recipes?q=recipe&page=1');

  window.history.replaceState(null, '', '/recipes?q=recipe&page=5');
  view.rerender(<RecipeExplorer recipes={firstPage} totalPages={10} />);
  for (const pageNumber of [3, 4, 5, 6, 7]) {
    expect(screen.getByRole('button', { name: `Page ${pageNumber}` })).toBeTruthy();
  }
  expect(screen.queryByRole('button', { name: 'Page 2' })).toBeNull();
  expect(screen.queryByRole('button', { name: 'Page 8' })).toBeNull();
  await user.click(screen.getByRole('button', { name: 'Last page' }));
  expect(push).toHaveBeenLastCalledWith('/recipes?q=recipe&page=10');
});

it('allows directly selecting any page from the status dropdown', async () => {
  const user = userEvent.setup();
  openExplorer('q=recipe', firstPage, 10);

  const dropdown = screen.getByRole<HTMLSelectElement>('combobox', { name: 'Choose recipe page' });
  expect(dropdown.querySelectorAll('option')).toHaveLength(10);
  await user.selectOptions(dropdown, '10');

  expect(push).toHaveBeenCalledWith('/recipes?q=recipe&page=10');
});

it('jumps to the typed page from the input between last page and next', async () => {
  const user = userEvent.setup();
  openExplorer('q=recipe', firstPage, 10);

  const nav = screen.getByRole('navigation', { name: 'Recipe pages' });
  const controls = Array.from(nav.querySelectorAll('button, input'))
    .map((control) => control.getAttribute('aria-label'));
  expect(controls.slice(-3)).toEqual(['Last page', 'Jump to page', 'Next page']);

  const pageInput = screen.getByRole<HTMLInputElement>('spinbutton', { name: 'Jump to page' });
  expect(pageInput.max).toBe('10');
  await user.clear(pageInput);
  await user.type(pageInput, '8{Enter}');

  expect(push).toHaveBeenCalledWith('/recipes?q=recipe&page=8');
});

it('resets pagination when changing cuisine and preserves the search term', async () => {
  const user = userEvent.setup();
  openExplorer('q=soup&page=2');
  await user.selectOptions(screen.getByRole('combobox', { name: 'Cuisine' }), 'Thai');
  expect(replace).toHaveBeenCalledWith('/recipes?q=soup&cuisine=Thai');
});

it('requests the selected category from page one and preserves the search term', async () => {
  const user = userEvent.setup();
  openExplorer('q=soup&page=2');

  await user.selectOptions(screen.getByRole('combobox', { name: 'Category' }), 'Beef');

  expect(replace).toHaveBeenCalledWith('/recipes?q=soup&category=Beef');
});

it('recovers from a search with no results by clearing all filters', async () => {
  const user = userEvent.setup();
  openExplorer('q=missing&cuisine=Thai&page=2&sort=desc');
  expect(screen.getByText(/No recipes found/)).toBeTruthy();
  await user.click(screen.getByRole('button', { name: 'Clear filters' }));
  expect(replace).toHaveBeenCalledWith('/recipes');
  expect(screen.getByRole<HTMLInputElement>('searchbox').value).toBe('');
  window.history.replaceState(null, '', '/recipes');
  cleanup();
  render(<RecipeExplorer recipes={recipes} totalPages={1} />, { wrapper: AuthProvider });
  expect(screen.getByRole('status').getAttribute('aria-label')).toBe('Showing 26 of 26 on page 1');
});
