import { mapRecipes } from './recipeList';

type ApiRecipe = {
  idMeal: string;
  strMeal: string;
  strMealThumb: string;
};

function isApiRecipe(recipe: unknown): recipe is ApiRecipe {
  if (typeof recipe !== 'object' || recipe === null) return false;

  return (
    'idMeal' in recipe &&
    typeof recipe.idMeal === 'string' &&
    recipe.idMeal.trim().length > 0 &&
    'strMeal' in recipe &&
    typeof recipe.strMeal === 'string' &&
    recipe.strMeal.trim().length > 0 &&
    'strMealThumb' in recipe &&
    typeof recipe.strMealThumb === 'string' &&
    recipe.strMealThumb.trim().length > 0
  );
}

export async function getRecipes(category = 'all', page = 1) {
  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) throw new Error('API_BASE_URL is missing.');

  const url = new URL('/api/recipes', baseUrl);
  url.searchParams.set('category', category);
  url.searchParams.set('page', String(page));

  const response = await fetch(url, {
    cache: 'no-store',
    signal: AbortSignal.timeout(10_000),
  });
  if (!response.ok) throw new Error(`Recipes API returned ${response.status}`);
  if (response.status === 204) return [];

  const data: unknown = await response.json();
  if (!Array.isArray(data) || !data.every(isApiRecipe)) {
    throw new Error('Invalid recipe data.');
  }
  return mapRecipes(data);
}
