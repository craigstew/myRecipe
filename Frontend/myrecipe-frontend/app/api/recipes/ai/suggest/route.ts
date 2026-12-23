import { isApiRecipe } from '@/app/recipes/getRecipes';
import { mapRecipes } from '@/app/recipes/recipeList';

export async function POST(request: Request) {
  const body = await request.json().catch(() => null);
  const ingredients = body?.ingredients;
  if (
    !Array.isArray(ingredients) ||
    ingredients.length < 1 ||
    ingredients.length > 10 ||
    !ingredients.every((item) => typeof item === 'string' && item.trim())
  ) {
    return new Response(null, { status: 400 });
  }

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) return new Response(null, { status: 500 });

  try {
    const response = await fetch(new URL('/api/recipes/ai/suggest', baseUrl), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ ingredients }),
      signal: AbortSignal.any([request.signal, AbortSignal.timeout(60_000)]),
    });
    if (!response.ok) return new Response(null, { status: response.status });

    const { message, needsMoreIngredients, matchingRecipes, recipes: ids } = await response.json();
    if (
      typeof message !== 'string' ||
      typeof needsMoreIngredients !== 'boolean' ||
      !Array.isArray(matchingRecipes) ||
      !matchingRecipes.every(isApiRecipe)
    ) {
      return new Response(null, { status: 502 });
    }

    // The model can suggest IDs that don't match any recipes in the catalogue.
    if (!needsMoreIngredients && ids?.length && !matchingRecipes.length) {
      return Response.json({
        message: 'I couldn’t find a matching recipe. Try adding another ingredient.',
        needsMoreIngredients: true,
        recipes: [],
      });
    }

    const recipes = needsMoreIngredients ? [] : mapRecipes(matchingRecipes).slice(0, 3);
    return Response.json({ message, needsMoreIngredients, recipes });
  } catch {
    return new Response(null, { status: 502 });
  }
}
