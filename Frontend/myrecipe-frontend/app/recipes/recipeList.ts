import type { HomeRecipe } from '../components/HomeRecipeComponent';

type ApiRecipe = {
  idMeal: string;
  strMeal: string;
  strMealThumb: string;
  strArea?: string | null;
  country?: string | null;
};

export type Recipe = HomeRecipe & { cuisine: string };

export function mapRecipes(data: ApiRecipe[]) {
  const recipes = new Map<string, Recipe>();
  for (const recipe of data) {
    const id = recipe.idMeal;
    if (recipes.has(id)) continue;
    recipes.set(id, {
      id,
      title: recipe.strMeal,
      imageSrc: recipe.strMealThumb,
      href: `/recipes/${id}`,
      cuisine: recipe.strArea?.trim() || recipe.country?.trim() || '',
    });
  }
  return Array.from(recipes.values());
}

export function filterByTitle<T extends HomeRecipe>(recipes: readonly T[], search: string) {
  const query = search.trim().toLowerCase();
  return recipes.filter((recipe) => recipe.title.toLowerCase().includes(query));
}

export function exploreRecipes(recipes: readonly Recipe[], params: Pick<URLSearchParams, 'get'>) {
  const cuisine = params.get('cuisine');
  const direction = params.get('sort') === 'desc' ? -1 : 1;
  const matches = filterByTitle(recipes, params.get('q') ?? '')
    .filter((recipe) => !cuisine || recipe.cuisine === cuisine)
    .sort((a, b) => direction * a.title.localeCompare(b.title, 'en'));

  const requested = Number(params.get('page'));
  const page = Number.isSafeInteger(requested) && requested > 0 ? requested : 1;
  const visible = matches.slice(0, page * 12);
  return { visible, total: matches.length, page };
}
