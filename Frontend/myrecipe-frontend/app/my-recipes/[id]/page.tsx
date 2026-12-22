'use client';

import Image from 'next/image';
import Link from 'next/link';
import { useParams, useRouter } from 'next/navigation';
import { useEffect, useState } from 'react';
import cookbook from '../../me/cookbook.webp';
import DeleteRecipeButton from '../../me/components/DeleteRecipeButton';
import { deleteUserRecipe } from '@/app/lib/deleteUserRecipe';
import { getSession } from '@/app/lib/session';

interface RecipeIngredient {
  name: string;
  amount: number;
  unit: string;
}

interface UserRecipe {
  idMeal: number;
  mealName: string;
  mealCategory: string;
  mealCountry: string;
  strInstructions: string;
  strMealThumb: string;
  ingredients: RecipeIngredient[];
}

type RecipeState =
  | { status: 'loading' }
  | { status: 'signed-out' }
  | { status: 'not-found' }
  | { status: 'error' }
  | { status: 'ready'; recipe: UserRecipe };

export default function MyRecipePage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [state, setState] = useState<RecipeState>({ status: 'loading' });
  const validId = /^\d+$/.test(id);

  async function handleDelete() {
    const result = await deleteUserRecipe(id);
    if (result === 'deleted' || result === 'not-found') {
      router.replace('/me?tab=my-recipes');
    }
    return result;
  }

  useEffect(() => {
    if (!validId) return;

    const controller = new AbortController();

    async function loadRecipe() {
      const session = getSession();
      if (!session) {
        setState({ status: 'signed-out' });
        return;
      }

      try {
        const response = await fetch(
          `/api/recipes/manage/${encodeURIComponent(id)}?userId=${encodeURIComponent(session.user.userId)}`,
          {
            headers: { Authorization: `Bearer ${session.bearerToken}` },
            cache: 'no-store',
            signal: controller.signal,
          },
        );

        if (response.status === 401) {
          setState({ status: 'signed-out' });
          return;
        }
        if (response.status === 404) {
          setState({ status: 'not-found' });
          return;
        }
        if (!response.ok) {
          throw new Error(`Recipe API returned ${response.status}`);
        }

        const recipe: UserRecipe = await response.json();
        if (!controller.signal.aborted) setState({ status: 'ready', recipe });
      } catch {
        if (!controller.signal.aborted) setState({ status: 'error' });
      }
    }

    loadRecipe();
    return () => controller.abort();
  }, [id, validId]);

  if (!validId || state.status === 'not-found') {
    return (
      <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12 sm:px-8">
        <h1 className="text-3xl font-bold text-[#173c33]">Recipe not found</h1>
        <Link className="mt-4 inline-block font-semibold text-[#146657] underline" href="/me?tab=my-recipes">
          Back to My recipes
        </Link>
      </main>
    );
  }

  if (state.status === 'loading') {
    return <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12" role="status">Loading recipe…</main>;
  }

  if (state.status === 'signed-out') {
    return (
      <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12">
        <p role="alert">
          Please <Link className="font-semibold underline" href="/login">log in</Link> to view
          your recipe.
        </p>
      </main>
    );
  }

  if (state.status === 'error') {
    return (
      <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12">
        <p role="alert">Couldn’t load this recipe. Please try again.</p>
        <Link className="mt-4 inline-block font-semibold text-[#146657] underline" href="/me?tab=my-recipes">
          Back to My recipes
        </Link>
      </main>
    );
  }

  const { recipe } = state;
  const image = recipe.strMealThumb.trim() ? recipe.strMealThumb : cookbook;

  return (
    <main className="relative flex-1 overflow-hidden bg-[#f5f8f5] text-[#172d29]">
      <div
        aria-hidden="true"
        className="pointer-events-none absolute inset-x-0 top-0 h-[34rem] bg-[radial-gradient(ellipse_at_top,_var(--tw-gradient-stops))] from-[#dfede4] via-[#f5f8f5] to-transparent"
      />
      <div className="relative mx-auto max-w-6xl px-5 py-7 sm:px-8 sm:py-10">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <Link
            href="/me?tab=my-recipes"
            className="group inline-flex min-h-11 items-center gap-2 rounded-full border border-[#d8e5dc] bg-white/80 px-4 text-sm font-semibold text-[#245b4d] shadow-sm transition hover:border-[#a9c8b7] hover:bg-white focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
          >
            <span aria-hidden="true" className="transition-transform group-hover:-translate-x-0.5">
              &larr;
            </span>
            My recipes
          </Link>
          {state.status === 'ready' && (
            <div className="flex items-center gap-2">
              <Link
                href={`/my-recipes/${encodeURIComponent(id)}/edit`}
                className="inline-flex min-h-11 items-center rounded-full border border-[#cbdcd3] bg-white px-4 text-sm font-semibold text-[#405e54] hover:bg-[#edf6f0] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
              >
                Edit recipe
              </Link>
              <DeleteRecipeButton
                title={state.recipe.mealName}
                onDelete={handleDelete}
                className="relative"
              />
            </div>
          )}
        </div>

        <article className="mt-7 sm:mt-9">
          <header className="grid items-center gap-7 md:grid-cols-[1.08fr_0.92fr] md:gap-10 lg:gap-14">
            <div className="group relative aspect-[4/3] overflow-hidden rounded-[2rem] bg-[#dfe9e1] shadow-[0_24px_70px_-35px_rgba(23,45,41,0.45)] md:aspect-[5/4]">
              <Image
                src={image}
                alt={recipe.mealName}
                fill
                unoptimized
                sizes="(min-width: 1280px) 600px, (min-width: 768px) 52vw, 100vw"
                className="object-cover transition-transform duration-700 ease-out group-hover:scale-[1.035]"
                priority
              />
              <span className="absolute bottom-4 left-4 rounded-full border border-white/60 bg-white/90 px-4 py-2 text-xs font-bold tracking-wide text-[#245b4d] shadow-sm backdrop-blur sm:bottom-5 sm:left-5">
                {recipe.mealCategory}
              </span>
            </div>

            <div className="flex flex-col items-start py-2 md:py-8">
              <p className="mb-3 text-xs font-bold tracking-[0.2em] text-[#35806b] uppercase">
                Your recipe
              </p>
              <h1 className="max-w-xl text-4xl leading-[1.08] font-bold tracking-tight text-[#173c33] text-balance sm:text-5xl lg:text-6xl">
                {recipe.mealName}
              </h1>
              <p className="mt-4 max-w-lg text-base leading-relaxed text-[#52665d] sm:text-lg">
                Gather what you need and follow your instructions below.
              </p>
              <div className="mt-6 flex flex-wrap gap-2">
                <span className="rounded-full bg-[#e5f0e8] px-4 py-2 text-sm font-semibold text-[#245b4d]">
                  {recipe.ingredients.length}{' '}
                  {recipe.ingredients.length === 1 ? 'ingredient' : 'ingredients'}
                </span>
                <span className="rounded-full border border-[#d8e5dc] bg-white/75 px-4 py-2 text-sm font-medium text-[#52665d]">
                  {recipe.mealCountry}
                </span>
              </div>
            </div>
          </header>

          <div className="mt-10 grid gap-5 lg:mt-14 lg:grid-cols-[0.85fr_1.15fr] lg:items-start lg:gap-6">
            <section
              aria-labelledby="ingredients-heading"
              className="rounded-[1.75rem] border border-[#e0e9e2] bg-white p-6 shadow-[0_12px_40px_-30px_rgba(23,45,41,0.3)] sm:p-8"
            >
              <p className="mb-1 text-xs font-bold tracking-[0.16em] text-[#6b8c7c] uppercase">
                Get ready
              </p>
              <h2 id="ingredients-heading" className="mb-6 text-2xl font-bold tracking-tight text-[#173c33]">
                Ingredients
              </h2>
              {recipe.ingredients.length > 0 ? (
                <ul className="divide-y divide-[#edf1ed]">
                  {recipe.ingredients.map((ingredient, index) => (
                    <li
                      key={`${ingredient.name}-${index}`}
                      className="flex items-start justify-between gap-4 py-3.5 first:pt-0 last:pb-0"
                    >
                      <span className="flex min-w-0 items-start gap-3 text-sm leading-relaxed text-[#263d35] sm:text-base">
                        <span aria-hidden="true" className="mt-2 size-1.5 shrink-0 rounded-full bg-[#5b9b7c]" />
                        {ingredient.name}
                      </span>
                      <span className="shrink-0 rounded-lg bg-[#f3f7f3] px-2.5 py-1 text-right text-xs leading-relaxed font-medium text-[#668073] sm:text-sm">
                        {ingredient.amount} {ingredient.unit}
                      </span>
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="text-sm leading-relaxed text-[#52665d]">
                  Ingredients are not available for this recipe.
                </p>
              )}
            </section>

            <section
              aria-labelledby="instructions-heading"
              className="rounded-[1.75rem] bg-[#123D32] px-6 pt-6 pb-7 text-[#F3F1E9] shadow-[0_20px_55px_-35px_rgba(16,59,51,0.75)] sm:px-8 sm:pt-8"
            >
              <p className="mb-1 text-xs font-bold tracking-[0.16em] text-[#8EB99F] uppercase">
                Step by step
              </p>
              <h2 id="instructions-heading" className="mb-6 text-2xl font-bold tracking-tight sm:text-3xl">
                Let’s make it
              </h2>
              <p className="whitespace-pre-line text-sm leading-7 text-[#F3F1E9] text-pretty sm:text-base sm:leading-8">
                {recipe.strInstructions}
              </p>
            </section>
          </div>
        </article>
      </div>
    </main>
  );
}
