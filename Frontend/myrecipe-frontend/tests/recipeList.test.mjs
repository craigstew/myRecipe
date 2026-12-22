import assert from 'node:assert/strict';
import { test } from 'vitest';
import { exploreRecipes, mapRecipes } from '../app/recipes/recipeList.ts';

const meals = Array.from({ length: 25 }, (_, i) => ({
  idMeal: String(i),
  strMeal: `Fish ${String(i).padStart(2, '0')}`,
  strMealThumb: 'fish.jpg',
  strArea: i % 2 ? 'Spanish' : 'Thai',
}));
const recipes = mapRecipes(meals);
const explore = (query) => exploreRecipes(recipes, new URLSearchParams(query));

test('keeps one card per ID, including its image, detail URL and cuisine fallback', () => {
  const meal = { ...meals[0], strArea: ' ', country: 'Norway' };
  assert.deepEqual(mapRecipes([meal, meal]), [
    { id: '0', title: 'Fish 00', imageSrc: 'fish.jpg', href: '/recipes/0', cuisine: 'Norway' },
  ]);
});

test('returns every recipe in the requested API page without client-side slicing', () => {
  for (const page of [1, 2, 3]) {
    const { visible, total } = explore(`page=${page}`);
    assert.deepEqual(visible, recipes);
    assert.equal(total, 25);
  }
});

test('filters and sorts the requested page', () => {
  const { visible, total } = explore('q=+FISH+&cuisine=Thai&sort=desc');
  assert.equal(total, 13);
  assert.equal(visible.length, 13);
  assert.equal(visible[0].id, '24');
  assert.ok(visible.every((recipe) => recipe.cuisine === 'Thai'));
  assert.equal(recipes[0].id, '0');
});

test('preserves API order by default and sorts only when a direction is selected', () => {
  const unsorted = mapRecipes([meals[2], meals[0]]);
  const titles = (query) => exploreRecipes(unsorted, new URLSearchParams(query)).visible.map(recipe => recipe.title);

  assert.deepEqual(titles(''), ['Fish 02', 'Fish 00']);
  assert.deepEqual(titles('sort=asc'), ['Fish 00', 'Fish 02']);
  assert.deepEqual(titles('sort=desc'), ['Fish 02', 'Fish 00']);
});

test('handles no matches and invalid page numbers', () => {
  assert.equal(explore('q=salmon').total, 0);
  assert.equal(explore('q=fish+24').visible[0].id, '24');
  for (const page of ['0', '-1', 'invalid', '1.5']) {
    assert.deepEqual(explore(`page=${page}`), explore(''));
  }
});
