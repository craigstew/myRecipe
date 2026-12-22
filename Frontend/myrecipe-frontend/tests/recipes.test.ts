import { describe, expect, it, vi } from 'vitest';
import { getRecipePage, getRecipes } from '@/app/recipes/getRecipes';
import { getHomeRecipes } from '@/app/recipes/getHomeRecipes';
import { meal, mockFetch } from './fixtures';

describe('recipe catalogue', () => {
  it('uses the API total-pages header when it is available', async () => {
    mockFetch().mockResolvedValue(Response.json(
      [meal(12, 'Pancakes')],
      { headers: { 'X-Total-Pages': '7' } },
    ));

    expect(await getRecipePage('all', 2)).toEqual({
      recipes: [
        { id: '12', title: 'Pancakes', imageSrc: '/meals/12.jpg', href: '/recipes/12', cuisine: '' },
      ],
      totalPages: 7,
    });
  });

  it('keeps the explorer loadable when the API does not include page metadata', async () => {
    mockFetch().mockResolvedValue(Response.json([meal(12, 'Pancakes')]));

    const result = await getRecipePage('all', 1);

    expect(result.totalPages).toBe(1);
    expect(result.recipes).toHaveLength(1);
  });

  it('discovers all pages when the API does not provide a page count', async () => {
    const request = mockFetch().mockImplementation(async input => {
      const page = Number(new URL(String(input)).searchParams.get('page'));
      const length = page < 3 ? 50 : 12;
      const recipes = Array.from({ length }, (_, index) =>
        meal((page - 1) * 50 + index + 1, `Recipe ${(page - 1) * 50 + index + 1}`),
      );
      return Response.json(recipes);
    });

    const result = await getRecipePage('all', 1);

    expect(result.totalPages).toBe(3);
    expect(request).toHaveBeenCalledTimes(3);
  });

  it('requests the supplied category and page and maps the first result for each ID', async () => {
    const request = mockFetch().mockResolvedValue(Response.json([
      { ...meal(12, 'Pancakes'), strArea: '  Canadian  ' },
      meal(12, 'Duplicate'),
    ]));

    expect(await getRecipes('Breakfast & brunch', 2)).toEqual([
      { id: '12', title: 'Pancakes', imageSrc: '/meals/12.jpg', href: '/recipes/12', cuisine: 'Canadian' },
    ]);
    const url = new URL(String(request.mock.calls[0][0]));
    expect(url.pathname).toBe('/api/recipes');
    expect(Object.fromEntries(url.searchParams)).toEqual({ category: 'Breakfast & brunch', page: '2' });
  });

  it('accepts an empty page without trying to parse a body', async () => {
    mockFetch().mockResolvedValue(new Response(null, { status: 204 }));
    expect(await getRecipes()).toEqual([]);
  });

  it.each([
    ['an unexpected wrapper', { meals: [] }],
    ['a null item among valid records', [meal(1), null]],
    ['a missing image', [{ ...meal(1), strMealThumb: null }]],
    ['a blank title', [meal(1, '  ')]],
    ['a non-string ID', [{ ...meal(1), idMeal: 1 }]],
  ])('rejects %s', async (_, data) => {
    mockFetch().mockResolvedValue(Response.json(data));
    await expect(getRecipes()).rejects.toThrow('Invalid recipe data');
  });

  it('distinguishes API failures from an empty list', async () => {
    mockFetch().mockResolvedValue(new Response(null, { status: 503 }));
    await expect(getRecipes()).rejects.toThrow('503');
  });

  it('fails before making a request when the API URL is missing', async () => {
    const request = mockFetch();
    vi.stubEnv('API_BASE_URL', '');
    await expect(getRecipes()).rejects.toThrow('API_BASE_URL');
    expect(request).not.toHaveBeenCalled();
  });
});

describe('homepage collections', () => {
  function serveCategories(categories: Record<string, ReturnType<typeof meal>[]>) {
    return mockFetch().mockImplementation(async input => {
      const category = new URL(String(input)).searchParams.get('category')!;
      const data = categories[category];
      return data ? Response.json(data) : new Response(null, { status: 503 });
    });
  }

  it('requests page one for all five rows and keeps each title paired with its own recipes', async () => {
    const request = serveCategories({
      all: [meal(1)], Breakfast: [meal(2)], Seafood: [meal(3)], Vegan: [meal(4)], Dessert: [meal(5)],
    });
    const { highlights } = await getHomeRecipes();
    expect(request).toHaveBeenCalledTimes(5);
    for (const [input] of request.mock.calls) {
      expect(new URL(String(input)).searchParams.get('page')).toBe('1');
    }
    expect(highlights.map(row => [row.title, row.picks[0].id])).toEqual([
      ['Featured recipes', '1'], ['Breakfast ideas', '2'], ['Fresh from the sea', '3'],
      ['Vegan favourites', '4'], ['Desserts', '5'],
    ]);
  });

  it('fills Featured after removing visible duplicates and keeps off-screen recipes searchable once', async () => {
    serveCategories({
      all: Array.from({ length: 16 }, (_, index) => meal(index + 1)),
      Breakfast: [meal(1), meal(2), ...Array.from({ length: 11 }, (_, index) => meal(index + 20))],
      Seafood: [], Vegan: [], Dessert: [],
    });
    const { highlights, recipes } = await getHomeRecipes();
    expect(highlights).toHaveLength(2);
    const [featured, breakfast] = highlights;
    expect(featured.picks.map(recipe => recipe.id)).toEqual(
      Array.from({ length: 12 }, (_, index) => String(index + 3)),
    );
    expect(breakfast.picks).toHaveLength(12);
    expect(recipes).toHaveLength(27);
    expect(recipes.map(recipe => recipe.id)).toEqual(expect.arrayContaining(['16', '30']));
    expect(recipes.filter(recipe => recipe.id === '1')).toHaveLength(1);
  });

  it('keeps successful categories when the mixed feed fails and other rows are empty', async () => {
    vi.spyOn(console, 'warn').mockImplementation(() => {});
    serveCategories({ Breakfast: [], Seafood: [], Vegan: [meal(9, 'Tofu')], Dessert: [] });
    const { highlights, recipes } = await getHomeRecipes();
    expect(highlights.map(row => row.title)).toEqual(['Vegan favourites']);
    expect(recipes.map(recipe => recipe.title)).toEqual(['Tofu']);
  });

  it('omits a featured row made entirely of recipes already on display', async () => {
    serveCategories({ all: [meal(1)], Breakfast: [], Seafood: [meal(1)], Vegan: [], Dessert: [] });
    expect((await getHomeRecipes()).highlights.map(row => row.title)).toEqual(['Fresh from the sea']);
  });

  it('returns no cards or suggestions when every request fails', async () => {
    vi.spyOn(console, 'warn').mockImplementation(() => {});
    mockFetch().mockRejectedValue(new Error('Offline'));
    expect(await getHomeRecipes()).toEqual({ recipes: [], highlights: [] });
  });
});
