'use client';

import Link from 'next/link';
import { useEffect, useState } from 'react';
import { getSession } from '@/app/lib/session';
import { deleteUserRecipe } from '@/app/lib/deleteUserRecipe';
import RecipeCollection from './RecipeCollection';
import DeleteRecipeButton from './DeleteRecipeButton';
import type { HomeRecipe } from '../../components/HomeRecipeComponent';

interface UserRecipeResponse {
  idMeal: number | string;
  mealName: string;
  mealCategory: string;
  mealCountry: string;
  strMealThumb: string;
}

type RecipesState =
  | { status: 'loading' }
  | { status: 'signed-out' }
  | { status: 'error' }
  | { status: 'ready'; recipes: HomeRecipe[] };

export default function MyRecipesTab() {
  const [state, setState] = useState<RecipesState>({ status: 'loading' });
  const [attempt, setAttempt] = useState(0);

  async function handleDelete(recipeId: string) {
    const result = await deleteUserRecipe(recipeId);
    if (result === 'signed-out') {
      setState({ status: 'signed-out' });
      return result;
    }

    if (result === 'deleted' || result === 'not-found') {
      setState((current) =>
        current.status === 'ready'
          ? {
              ...current,
              recipes: current.recipes.filter((recipe) => recipe.id !== recipeId),
            }
          : current,
      );
    }
    return result;
  }

  useEffect(() => {
    const controller = new AbortController();

    async function loadRecipes() {
      const session = getSession();
      if (!session) {
        setState({ status: 'signed-out' });
        return;
      }

      try {
        const response = await fetch(
          `/api/recipes/manage?userId=${encodeURIComponent(session.user.userId)}`,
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
        if (!response.ok) {
          throw new Error(`Recipes API returned ${response.status}`);
        }

        const recipes: UserRecipeResponse[] = await response.json();
        if (!controller.signal.aborted) {
          setState({
            status: 'ready',
            recipes: recipes.map((recipe) => ({
              id: String(recipe.idMeal),
              title: recipe.mealName,
              description: [recipe.mealCategory, recipe.mealCountry]
                .filter(Boolean)
                .join(' · '),
              imageSrc: recipe.strMealThumb,
              href: `/my-recipes/${encodeURIComponent(recipe.idMeal)}`,
              unoptimized: true,
            })),
          });
        }
      } catch {
        if (!controller.signal.aborted) setState({ status: 'error' });
      }
    }

    loadRecipes();
    return () => controller.abort();
  }, [attempt]);

  return (
    <div>
      <div className="mb-6 flex justify-end">
        <Link
          href="/my-recipes"
          className="inline-flex min-h-12 items-center justify-center gap-2 rounded-xl bg-[#164a3d] px-5 py-3 font-semibold text-white transition-colors hover:bg-[#103b31] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164a3d]"
        >
          <svg
            aria-hidden="true"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            className="size-5"
          >
            <path d="M12 5v14m-7-7h14" />
          </svg>
          Create Recipe
        </Link>
      </div>

      {state.status === 'loading' && (
        <p role="status" className="text-[#405e54]">Loading your recipes…</p>
      )}
      {state.status === 'signed-out' && (
        <p role="alert">
          Please <Link className="font-semibold underline" href="/login">log in again</Link> to
          see your recipes.
        </p>
      )}
      {state.status === 'error' && (
        <div className="flex flex-wrap items-center gap-4">
          <p role="alert">Couldn’t load your recipes.</p>
          <button
            type="button"
            className="min-h-12 cursor-pointer rounded-xl bg-[#164a3d] px-6 py-3 font-semibold text-white hover:bg-[#103b31]"
            onClick={() => {
              setState({ status: 'loading' });
              setAttempt((previous) => previous + 1);
            }}
          >
            Try again
          </button>
        </div>
      )}
      {state.status === 'ready' && (
        <RecipeCollection
          recipes={state.recipes}
          renderAction={(recipe) => (
            <DeleteRecipeButton
              title={recipe.title}
              onDelete={() => handleDelete(recipe.id)}
            />
          )}
          emptyTitle="No recipes yet"
          emptyMessage="Recipes you create will appear here. Browse the collection for inspiration."
          linkLabel="Find inspiration"
        />
      )}
    </div>
  );
}
