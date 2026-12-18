import { mapRecipes } from './recipeList';

export async function getRecipes() {
  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) throw new Error('API_BASE_URL is missing.');

  const response = await fetch(new URL('/api/recipes', baseUrl));
  if (!response.ok) throw new Error(`Recipes API returned ${response.status}`);

  return mapRecipes(await response.json());
}
