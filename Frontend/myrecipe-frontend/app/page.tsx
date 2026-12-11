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

async function SeafoodRecipes() {
  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) throw new Error('API_BASE_URL is missing.');

  const res = await fetch(new URL('/api/recipes', baseUrl));
  if (!res.ok) throw new Error(`Recipes API returned ${res.status}`);

  const data: ApiRecipe[] = await res.json();
  const recipes = data.map((recipe) => ({
    id: recipe.idMeal,
    title: recipe.strMeal,
    imageSrc: recipe.strMealThumb,
    href: `/recipes/${recipe.idMeal}`,
  }));

  return <HomeRecipeCarousel recipes={recipes} />;
}

export default function Home() {
  return (
    <main className="min-h-screen bg-[#f6f9f7] text-[#172d29]">
      <div className="mx-auto flex flex-col gap-10 px-5 pt-12 pb-10 sm:gap-14 sm:px-8 sm:pt-16 lg:pt-20">
        <div className="flex flex-col gap-6 sm:gap-8">
          <div className="flex max-w-3xl flex-col gap-3 sm:gap-4">
            <h1 className="text-4xl leading-[1.05] font-bold tracking-tight text-balance sm:text-7xl lg:text-8xl">
              A little inspiration from the sea.
            </h1>
            <p className="max-w-2xl text-base leading-relaxed text-[#4b615a] sm:text-lg">
              Find a seafood recipe, open the details and save the ones you
              love.
            </p>
          </div>
          <SearchRecipeName />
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
