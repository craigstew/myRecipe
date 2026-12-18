import { Suspense } from 'react';
import { getRecipes } from './getRecipes';
import RecipeExplorer from './RecipeExplorer';

export const metadata = { title: 'Explore recipes | myRecipe' };

async function Recipes() {
  const recipes = await getRecipes();
  if (!recipes.length) {
    return <p role="status">No seafood recipes are available right now.</p>;
  }
  return <RecipeExplorer recipes={recipes} />;
}

export default function RecipesPage() {
  return (
    <main className="mx-auto w-full max-w-7xl flex-1 px-5 py-10 sm:px-8 sm:py-14">
      <h1 className="mb-8 text-4xl font-bold tracking-tight sm:text-6xl">
        Explore recipes
      </h1>
      <Suspense fallback={<p role="status">Loading seafood recipes…</p>}>
        <Recipes />
      </Suspense>
    </main>
  );
}
