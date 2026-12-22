import { getRecipes } from './getRecipes';

const collections = [
  { category: 'all', title: 'Featured recipes' },
  { category: 'Breakfast', title: 'Breakfast ideas' },
  { category: 'Seafood', title: 'Fresh from the sea' },
  { category: 'Vegan', title: 'Vegan favourites' },
  { category: 'Dessert', title: 'Desserts' },
];

export async function getHomeRecipes() {
  const results = await Promise.all(
    collections.map(async ({ category, title }) => {
      try {
        const recipes = await getRecipes(category, 1);
        return { category, title, recipes };
      } catch (error) {
        console.warn(`Could not load ${category} recipes.`, error);
        return { category, title, recipes: [] };
      }
    }),
  );

  const recipes = results.flatMap(row => row.recipes);
  const searchRecipes = new Map(recipes.map(recipe => [recipe.id, recipe]));
  // Reserve each category's visible picks before filling the featured row.
  const [featured, ...categories] = results;
  const highlights = categories.map(row => ({
    category: row.category,
    title: row.title,
    picks: row.recipes.slice(0, 12),
  }));
  const displayed = new Set(highlights.flatMap(row => row.picks.map(recipe => recipe.id)));
  highlights.unshift({
    category: 'all',
    title: featured.title,
    picks: featured.recipes.filter(recipe => !displayed.has(recipe.id)).slice(0, 12),
  });

  return {
    recipes: Array.from(searchRecipes.values()),
    highlights: highlights.filter(row => row.picks.length > 0),
  };
}
