import { expect, it } from 'vitest';
import { POST } from '@/app/api/recipes/ai/suggest/route';
import { meal, mockFetch } from './fixtures';

function suggest(ingredients: unknown) {
  return POST(new Request('https://app.example.test/api/recipes/ai/suggest', {
    method: 'POST',
    body: JSON.stringify({ ingredients }),
  }));
}

it('forwards only ingredients and returns linked cards from the backend matches', async () => {
  const fetch = mockFetch().mockResolvedValueOnce(Response.json({
    message: 'Here is a match.',
    needsMoreIngredients: false,
    recipes: ['42', '99'],
    matchingRecipes: [{ ...meal(42, 'Chicken congee'), strInstructions: 'Simmer the rice.' }],
  }));
  const response = await suggest(['chicken', 'rice']);
  expect(fetch).toHaveBeenCalledWith(new URL('https://api.example.test/api/recipes/ai/suggest'), expect.objectContaining({
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ ingredients: ['chicken', 'rice'] }),
  }));
  expect(await response.json()).toEqual({
    message: 'Here is a match.',
    needsMoreIngredients: false,
    recipes: [{ id: '42', title: 'Chicken congee', href: '/recipes/42', imageSrc: '/meals/42.jpg', cuisine: '' }],
  });
});

it('passes on a request for more ingredients without showing any cards', async () => {
  mockFetch().mockResolvedValueOnce(Response.json({
    message: 'Do you have any vegetables?', needsMoreIngredients: true, matchingRecipes: [],
  }));
  expect(await (await suggest(['rice'])).json()).toEqual({
    message: 'Do you have any vegetables?', needsMoreIngredients: true, recipes: [],
  });
});

it('asks for more ingredients if none of the suggested IDs match real recipes', async () => {
  mockFetch().mockResolvedValueOnce(Response.json({
    message: 'Here is a match.', needsMoreIngredients: false, recipes: ['99'], matchingRecipes: [],
  }));
  const response = await suggest(['rice']);
  expect(await response.json()).toEqual({
    message: expect.stringMatching(/couldn’t find/), needsMoreIngredients: true, recipes: [],
  });
});

it('rejects invalid lists without calling the recipe service', async () => {
  const fetch = mockFetch();
  for (const invalid of [null, 'rice', [], [' '], [123], Array(11).fill('rice')]) {
    expect((await suggest(invalid)).status).toBe(400);
  }
  expect(fetch).not.toHaveBeenCalled();
});

it('keeps backend diagnostics private and handles a malformed response or connection failure', async () => {
  mockFetch()
    .mockResolvedValueOnce(new Response('Internal diagnostics', { status: 500 }))
    .mockResolvedValueOnce(Response.json({ message: 'Incomplete' }))
    .mockRejectedValueOnce(new Error('Offline'));
  for (const status of [500, 502, 502]) {
    const response = await suggest(['rice']);
    expect(response.status).toBe(status);
    expect(await response.text()).toBe('');
  }
});
