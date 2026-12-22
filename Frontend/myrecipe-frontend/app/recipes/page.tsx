import { Suspense } from 'react';
import { getRecipePage } from './getRecipes';
import RecipeExplorer from './RecipeExplorer';
import { RECIPE_CATEGORIES } from './recipeList';

export const metadata = { title: 'Explore recipes | myRecipe' };

async function Recipes({
  searchParams,
}: {
  searchParams: Promise<{ page?: string; category?: string }>;
}) {
  const { page: requestedPage, category: requestedCategory } = await searchParams;
  const parsedPage = Number(requestedPage);
  const page = Number.isSafeInteger(parsedPage) && parsedPage > 0 ? parsedPage : 1;
  const category = RECIPE_CATEGORIES.find((option) => option === requestedCategory) ?? 'all';
  const { recipes, totalPages } = await getRecipePage(category, page);
  if (!recipes.length) {
    return <p role="status">No recipes are available right now.</p>;
  }
  return <RecipeExplorer recipes={recipes} totalPages={totalPages} />;
}

export default function RecipesPage({
  searchParams,
}: {
  searchParams: Promise<{ page?: string; category?: string }>;
}) {
  return (
    <main className="mx-auto w-full max-w-7xl flex-1 px-5 py-10 sm:px-8 sm:py-14">
      <h1 className="mb-8 text-4xl font-bold tracking-tight sm:text-6xl">
        Explore recipes
      </h1>
      <Suspense fallback={<p role="status">Loading recipes…</p>}>
        <Recipes searchParams={searchParams} />
      </Suspense>
    </main>
  );
}
