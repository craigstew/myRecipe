import { Suspense } from 'react';
import HomeRecipeCarousel from './components/HomeRecipeCarousel';
import HomeSignupCTA from './components/HomeSignupCTA';
import SearchRecipeName from './components/SearchRecipeName';
import Link from 'next/link';
import { getHomeRecipes } from './recipes/getHomeRecipes';

async function FoodRecipes() {
  const { recipes, highlights } = await getHomeRecipes();

  if (!recipes.length) {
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

  return (
    <>
      <SearchRecipeName recipes={recipes} />
      {highlights.map(({ category, title, picks }) => (
        <HomeRecipeCarousel key={title} category={category} title={title} recipes={picks} />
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
        <HomeSignupCTA />
      </div>
    </main>
  );
}
