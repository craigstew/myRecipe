import { getRecipes } from '@/app/recipes/getRecipes';
import { mapRecipes } from '@/app/recipes/recipeList';
import type { Favourite } from '@/app/types/favourite';

const headers = { 'Cache-Control': 'private, no-store' };

async function updateFavourite(request: Request) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const recipeId = new URL(request.url).searchParams.get('recipeId');
  if (!recipeId || !/^\d+$/.test(recipeId)) {
    return new Response(null, { status: 400, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const path = `/api/recipes/${recipeId}/favourite`;
    const url = new URL(request.method === 'DELETE' ? `${path}/delete` : path, baseUrl);
    const response = await fetch(url, {
      method: request.method,
      headers: { Authorization: authorization },
      signal: request.signal,
    });

    // A 409 means the recipe is already in the requested state.
    if (response.ok || response.status === 409) {
      return new Response(null, { status: 204, headers });
    }
    return new Response(null, { status: response.status, headers });
  } catch {
    return new Response(null, { status: 502, headers });
  }
}

export { updateFavourite as POST, updateFavourite as DELETE };

// The catalogue only contains seafood, but users can save other meals too.
async function findRecipe(baseUrl: string, id: string, signal: AbortSignal) {
  if (!/^\d+$/.test(id)) return null;

  const response = await fetch(new URL(`/api/recipes/${id}`, baseUrl), { signal });
  if (response.status === 404) return null;
  if (!response.ok) throw new Error(`Recipe API returned ${response.status}`);

  const data = await response.json();
  const recipe = Array.isArray(data) ? data[0] : data;
  if (recipe?.idMeal !== id || !recipe.strMeal || !recipe.strMealThumb) return null;

  return mapRecipes([recipe])[0];
}

export async function GET(request: Request) {
  const authorization = request.headers.get('authorization');
  if (!authorization?.startsWith('Bearer ')) {
    return new Response(null, { status: 401, headers });
  }

  const params = new URL(request.url).searchParams;
  const userId = params.get('userId');
  if (!userId || !/^\d+$/.test(userId)) {
    return new Response(null, { status: 400, headers });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500, headers });

  try {
    const response = await fetch(new URL(`/api/users/${userId}/favourites`, baseUrl), {
      headers: { Authorization: authorization },
      cache: 'no-store',
      signal: request.signal,
    });
    if (!response.ok) return new Response(null, { status: response.status, headers });

    const favourites: Favourite[] = await response.json();
    const ids = [...new Set(favourites.map((favourite) => favourite.idMeal))];
    if (params.has('idsOnly')) return Response.json(ids, { headers });
    if (ids.length === 0) {
      return Response.json({ recipes: [], unavailableCount: 0 }, { headers });
    }

    const catalogue = await getRecipes();
    const byId = new Map(catalogue.map((recipe) => [recipe.id, recipe]));
    const matches = await Promise.allSettled(
      ids.map((id) => byId.get(id) ?? findRecipe(baseUrl, id, request.signal)),
    );
    const recipes = matches.flatMap((match) =>
      match.status === 'fulfilled' && match.value ? [match.value] : [],
    );
    if (!recipes.length && matches.some((match) => match.status === 'rejected')) {
      return new Response(null, { status: 502, headers });
    }
    return Response.json({ recipes, unavailableCount: ids.length - recipes.length }, { headers });
  } catch {
    return new Response(null, { status: 502, headers });
  }
}
