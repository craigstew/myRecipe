import { Suspense } from 'react';
import HomeRecipeCarousel from './components/HomeRecipeCarousel';
import SearchRecipeName from './components/SearchRecipeName';
import { FaHeart } from 'react-icons/fa';
import Link from 'next/link';
import { getRecipes } from './recipes/getRecipes';

const collections = [
  { category: 'all', title: 'Featured recipes' },
  { category: 'Breakfast', title: 'Breakfast ideas' },
  { category: 'Seafood', title: 'Fresh from the sea' },
  { category: 'Vegan', title: 'Vegan favourites' },
  { category: 'Dessert', title: 'Desserts' },
];

async function FoodRecipes() {
  const results = await Promise.all(
    collections.map(async ({ category, title }) => {
      try {
        const recipes = await getRecipes(category, 1);
        return { title, recipes };
      } catch (error) {
        console.warn(`Could not load ${category} recipes.`, error);
        return { title, recipes: [] };
      }
    }),
  );

  const rows = results.filter(row => row.recipes.length > 0);
  if (!rows.length) {
    return (
      <section className="flex flex-col items-start gap-5 rounded-2xl border border-[#cbdcd3] bg-white p-6 sm:flex-row sm:items-center sm:justify-between sm:p-8">
        <div role="status">
          <h2 className="text-xl font-semibold tracking-tight sm:text-2xl">
            Recipes are unavailable right now
          </h2>
          <p className="mt-2 text-[#4b615a]">
            Try again in a moment or come back later.
          </p>
        </div>
        <form
          action="/"
          method="get"
        >
          <button
            type="submit"
            className="min-h-12 cursor-pointer rounded-xl bg-[#146657] px-5 py-3 font-semibold whitespace-nowrap text-white transition-colors hover:bg-[#104f43] active:bg-[#0d4136] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
          >
            Try again
          </button>
        </form>
      </section>
    );
  }

  const recipes = rows.flatMap(row => row.recipes);
  const searchRecipes = new Map(recipes.map(recipe => [recipe.id, recipe]));
  const [featured, ...categories] = results;
  const highlights = categories.map(row => ({
    title: row.title,
    picks: row.recipes.slice(0, 12),
  }));
  const displayed = new Set(highlights.flatMap(row => row.picks.map(recipe => recipe.id)));
  highlights.unshift({
    title: featured.title,
    picks: featured.recipes.filter(recipe => !displayed.has(recipe.id)).slice(0, 12),
  });

  return (
    <>
      <SearchRecipeName recipes={Array.from(searchRecipes.values())} />
      {highlights.map(({ title, picks }) => picks.length > 0 && (
        <HomeRecipeCarousel key={title} title={title} recipes={picks} />
      ))}
      <div className="flex flex-col items-center gap-3">
        <Link
          href="/recipes"
          className="rounded-xl bg-[#146657] px-7 py-3 font-semibold text-white hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
        >
          Explore more recipes
        </Link>
        <p className="text-sm text-[#52665d]">Recipes from TheMealDB</p>
      </div>
    </>
  );
}

export default function Home() {
  return (
    <main className="flex-1 bg-[#f6f9f7] text-[#172d29]">
      <div className="mx-auto flex flex-col gap-10 px-5 pt-12 pb-10 sm:gap-14 sm:px-8 sm:pt-16 lg:pt-20">
        <div className="flex max-w-3xl flex-col gap-3 sm:gap-4">
          <h1 className="text-4xl leading-[1.05] font-bold tracking-tight text-balance sm:text-7xl lg:text-8xl">
            What’s cooking today?
          </h1>
          <p className="max-w-2xl text-base leading-relaxed text-[#4b615a] sm:text-lg">
            Find a recipe for breakfast, dinner or something sweet.
          </p>
        </div>

        <Suspense fallback={<p>Loading recipes…</p>}>
          <FoodRecipes />
        </Suspense>
        <section
          aria-labelledby="save-recipes-heading"
          className="flex flex-col gap-6 rounded-3xl bg-linear-to-br from-[#194e42] to-[#103b33] p-6 text-white sm:p-8 md:flex-row md:items-center md:justify-between lg:px-10 lg:py-9"
        >
          <div className="max-w-xl space-y-2">
            <h2
              id="save-recipes-heading"
              className="text-2xl leading-tight font-semibold tracking-tight sm:text-3xl"
            >
              Keep your best bites close.
            </h2>
            <p className="text-sm leading-relaxed text-[#d5ebe2] sm:text-base">
              Create a free account to save recipes and build your personal
              cookbook.
            </p>
          </div>
          <Link
            href={'/signup'}
            className="inline-flex min-h-12 w-full shrink-0 cursor-pointer items-center justify-center gap-2.5 rounded-xl bg-[#f4fbf7] px-5 py-3 text-center text-sm leading-snug font-semibold text-[#174c40] transition-colors hover:bg-[#e2f3e9] active:bg-[#d4ebe0] focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-white md:w-auto"
          >
            <FaHeart
              aria-hidden="true"
              className="size-4 shrink-0"
            />
            <span>Create my free account</span>
          </Link>
        </section>
      </div>
    </main>
  );
}
