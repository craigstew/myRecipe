// @vitest-environment jsdom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { cleanup, fireEvent, render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import HomeRecipeCarousel from '@/app/components/HomeRecipeCarousel';
import SearchRecipeName from '@/app/components/SearchRecipeName';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal } from './fixtures';

const push = vi.hoisted(() => vi.fn());
vi.mock('next/navigation', () => ({ useRouter: () => ({ push }) }));

const recipes = mapRecipes([meal(1, 'Fish pie'), meal(2, 'Fish tacos'), meal(3, 'Apple pie')]);

afterEach(cleanup);

describe('homepage search', () => {
  beforeEach(() => {
    Object.defineProperty(Element.prototype, 'scrollIntoView', { configurable: true, value: vi.fn() });
    render(<SearchRecipeName recipes={recipes} />);
  });

  afterEach(() => {
    Reflect.deleteProperty(Element.prototype, 'scrollIntoView');
  });

  it('ignores whitespace and lists matching links across categories', async () => {
    const user = userEvent.setup();
    const input = screen.getByRole('combobox');
    await user.type(input, '   ');
    expect(screen.queryByRole('listbox')).toBeNull();
    await user.type(input, 'PIE ');
    expect(screen.getByRole('status').textContent).toBe('2 recipes found');
    expect(screen.getAllByRole('option').map(option => option.getAttribute('href')))
      .toEqual(['/recipes/1', '/recipes/3']);
  });

  it('wraps keyboard selection and opens the selected result', async () => {
    const user = userEvent.setup();
    const input = screen.getByRole('combobox');
    await user.type(input, 'fish{ArrowUp}');
    const last = screen.getByRole('option', { name: 'Fish tacos', selected: true });
    expect(input.getAttribute('aria-activedescendant')).toBe(last.id);
    await user.keyboard('{ArrowDown}{Enter}');
    expect(push).toHaveBeenCalledWith('/recipes/1');
    expect(input.getAttribute('aria-expanded')).toBe('false');
  });

  it('waits for a choice when submitting multiple matches', async () => {
    const user = userEvent.setup();
    await user.type(screen.getByRole('combobox'), 'fish{Enter}');
    expect(push).not.toHaveBeenCalled();
    expect(screen.getByRole('option', { selected: true }).textContent).toContain('Fish pie');
    await user.keyboard('{ArrowDown}{Enter}');
    expect(push).toHaveBeenCalledWith('/recipes/2');
  });

  it('clears an old selection when the query changes and opens a single match directly', async () => {
    const user = userEvent.setup();
    const input = screen.getByRole('combobox');
    await user.type(input, 'fish{ArrowUp} pie');
    expect(input.hasAttribute('aria-activedescendant')).toBe(false);
    await user.click(screen.getByRole('button', { name: 'Search' }));
    expect(push).toHaveBeenCalledWith('/recipes/1');
  });

  it('keeps unmatched searches on the page and dismisses suggestions with Escape', async () => {
    const user = userEvent.setup();
    const input = screen.getByRole('combobox');
    await user.type(input, 'carrot{Enter}');
    expect(screen.getByText(/No recipes found/)).toBeTruthy();
    expect(push).not.toHaveBeenCalled();
    await user.keyboard('{Escape}');
    expect(screen.queryByRole('listbox')).toBeNull();
    expect(document.activeElement).toBe(input);
  });
});

describe('homepage carousels', () => {
  beforeEach(() => {
    vi.stubGlobal('ResizeObserver', class {
      observe() {}
      disconnect() {}
    });
  });

  it('links each card to its recipe and omits arrows for one item', () => {
    render(<HomeRecipeCarousel title="Desserts" category="Dessert" recipes={recipes.slice(2)} />);
    const row = within(screen.getByRole('region', { name: 'Desserts' }));
    expect(row.getByRole('link', { name: /Apple pie/ }).getAttribute('href')).toBe('/recipes/3');
    expect(row.getByRole('link', { name: 'View all Dessert recipes' }).getAttribute('href'))
      .toBe('/recipes?category=Dessert');
    expect(row.queryByRole('button')).toBeNull();
  });

  it('shows an empty state without an empty list or controls', () => {
    render(<HomeRecipeCarousel title="Breakfast" category="Breakfast" recipes={[]} />);
    expect(screen.getByText(/No recipes available/)).toBeTruthy();
    expect(screen.queryByRole('list')).toBeNull();
    expect(screen.queryByRole('button')).toBeNull();
    expect(screen.getByRole('link', { name: 'View all Breakfast recipes' }).getAttribute('href'))
      .toBe('/recipes?category=Breakfast');
  });

  it('moves only the chosen row by a card and gap and disables arrows at the ends', async () => {
    const user = userEvent.setup();
    render(
      <>
        <HomeRecipeCarousel title="Seafood" category="Seafood" recipes={recipes.slice(0, 2)} />
        <HomeRecipeCarousel title="Desserts" category="Dessert" recipes={recipes.slice(2)} />
      </>,
    );
    const list = screen.getByRole('list', { name: 'Seafood' });
    const other = screen.getByRole('list', { name: 'Desserts' });
    const back = screen.getByRole<HTMLButtonElement>('button', { name: 'Previous recipes in Seafood' });
    const next = screen.getByRole<HTMLButtonElement>('button', { name: 'Next recipes in Seafood' });
    expect(next.getAttribute('aria-controls')).toBe(list.id);
    expect(list.id).not.toBe(other.id);

    // jsdom does not perform layout or native scrolling.
    Object.defineProperties(list, { clientWidth: { value: 200 }, scrollWidth: { value: 416 } });
    list.style.columnGap = '16px';
    const card = within(list).getAllByRole('listitem')[0];
    vi.spyOn(card, 'getBoundingClientRect').mockReturnValue(new DOMRect(0, 0, 200, 100));
    list.scrollBy = vi.fn();
    other.scrollBy = vi.fn();
    fireEvent.scroll(list);
    expect(back.disabled).toBe(true);
    expect(next.disabled).toBe(false);
    await user.click(next);
    expect(list.scrollBy).toHaveBeenCalledWith(expect.objectContaining({ left: 216 }));
    expect(other.scrollBy).not.toHaveBeenCalled();

    list.scrollLeft = 216;
    fireEvent.scroll(list);
    expect(next.disabled).toBe(true);
    expect(back.disabled).toBe(false);
    await user.click(back);
    expect(list.scrollBy).toHaveBeenLastCalledWith(expect.objectContaining({ left: -216 }));
  });
});
