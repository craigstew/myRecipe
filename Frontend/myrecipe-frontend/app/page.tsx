import { Suspense } from 'react';
import HomeRecipeCarousel from './components/HomeRecipeCarousel';
import SearchRecipeName from './components/SearchRecipeName';
import { FaHeart } from 'react-icons/fa';
import Link from 'next/link';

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

async function getSeafoodRecipes(): Promise<ApiRecipe[] | null> {
  try {
    const baseUrl = process.env.API_BASE_URL;
    if (!baseUrl) throw new Error('API_BASE_URL is missing.');

    const res = await fetch(new URL('/api/recipes', baseUrl), {
      cache: 'no-store',
      signal: AbortSignal.timeout(10_000),
    });
    if (!res.ok) throw new Error(`Recipes API returned ${res.status}`);
    if (res.status === 204) return [];

    const data: unknown = await res.json();
    if (!Array.isArray(data) || !data.every(isApiRecipe)) {
      throw new Error('Invalid recipe data.');
    }
    return data;
  } catch (error) {
    console.warn('Could not load seafood recipes.', error);
    return null;
  }
}

async function SeafoodRecipes() {
  const data = await getSeafoodRecipes();
  if (!data?.length) {
    return (
      <section className="flex flex-col items-start gap-5 rounded-2xl border border-[#cbdcd3] bg-white p-6 sm:flex-row sm:items-center sm:justify-between sm:p-8">
        <div role="status">
          <h2 className="text-xl font-semibold tracking-tight sm:text-2xl">
            {data === null
              ? 'We couldn’t load the recipes'
              : 'No seafood recipes are available right now'}
          </h2>
          <p className="mt-2 text-[#4b615a]">
            Try again in a moment or come back later.
          </p>
        </div>
        <form action="/" method="get">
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

  const recipes = data.map((recipe) => ({
    id: recipe.idMeal,
    title: recipe.strMeal,
    imageSrc: recipe.strMealThumb,
    href: `/recipes/${recipe.idMeal}`,
  }));

  return (
    <>
      <SearchRecipeName recipes={recipes} />
      <HomeRecipeCarousel recipes={recipes} />
      <Link
        href="/recipes"
        className="self-center rounded-xl bg-[#146657] px-7 py-3 font-semibold text-white hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
      >
        Show More
      </Link>
    </>
  );
}

export default function Home() {
  return (
    <main className="flex-1 bg-[#f6f9f7] text-[#172d29]">
      <div className="mx-auto flex flex-col gap-10 px-5 pt-12 pb-10 sm:gap-14 sm:px-8 sm:pt-16 lg:pt-20">
        <div className="flex max-w-3xl flex-col gap-3 sm:gap-4">
          <h1 className="text-4xl leading-[1.05] font-bold tracking-tight text-balance sm:text-7xl lg:text-8xl">
            A little inspiration from the sea.
          </h1>
          <p className="max-w-2xl text-base leading-relaxed text-[#4b615a] sm:text-lg">
            Find a seafood recipe, open the details and save the ones you
            love.
          </p>
        </div>

        <Suspense fallback={<p>Loading recipes…</p>}>
          <SeafoodRecipes />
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
              seafood cookbook.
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
