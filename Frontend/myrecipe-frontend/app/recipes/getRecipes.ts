import { mapRecipes, type Recipe } from './recipeList';

type ApiRecipe = {
  idMeal: string;
  strMeal: string;
  strMealThumb: string;
};

export function isApiRecipe(recipe: unknown): recipe is ApiRecipe {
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

async function fetchRecipePage(category: string, page: number) {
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
  if (response.status === 204) {
    return {
      recipes: [] as Recipe[],
      rawCount: 0,
      totalPagesHeader: response.headers.get('X-Total-Pages'),
    };
  }

  const data: unknown = await response.json();
  if (!Array.isArray(data) || !data.every(isApiRecipe)) {
    throw new Error('Invalid recipe data.');
  }
  return {
    recipes: mapRecipes(data),
    rawCount: data.length,
    totalPagesHeader: response.headers.get('X-Total-Pages'),
  };
}

export async function getRecipePage(category = 'all', page = 1) {
  const result = await fetchRecipePage(category, page);
  if (result.totalPagesHeader !== null) {
    const totalPages = Number(result.totalPagesHeader);
    if (!Number.isSafeInteger(totalPages) || totalPages < 0) {
      throw new Error('Invalid recipe pagination metadata.');
    }

    return { recipes: result.recipes, totalPages };
  }

  let totalPages = page;
  let pageToInspect = result;
  while (pageToInspect.rawCount === 50) {
    const nextPage = await fetchRecipePage(category, totalPages + 1);
    if (nextPage.totalPagesHeader !== null) {
      const discoveredTotalPages = Number(nextPage.totalPagesHeader);
      if (!Number.isSafeInteger(discoveredTotalPages) || discoveredTotalPages < 0) {
        throw new Error('Invalid recipe pagination metadata.');
      }
      totalPages = discoveredTotalPages;
      break;
    }
    if (nextPage.rawCount === 0) break;
    if (
      nextPage.rawCount === 50 &&
      nextPage.recipes.every((recipe, index) => recipe.id === pageToInspect.recipes[index]?.id)
    ) {
      throw new Error('Could not determine the recipe page count because the API repeated a page.');
    }

    totalPages += 1;
    pageToInspect = nextPage;
  }

  return { recipes: result.recipes, totalPages };
}

export async function getRecipes(category = 'all', page = 1) {
  return (await fetchRecipePage(category, page)).recipes;
}
