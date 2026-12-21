import Link from 'next/link';
import { useEffect, useState } from 'react';
import { getFavourites, type FavouritesResult } from '../getFavourites';
import RecipeCollection from './RecipeCollection';

type FavouritesState = { status: 'loading' } | FavouritesResult;

export default function FavouritesTab() {
  const [state, setState] = useState<FavouritesState>({ status: 'loading' });
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    async function loadFavourites() {
      try {
        const result = await getFavourites(controller.signal);
        if (!controller.signal.aborted) setState(result);
      } catch {
        if (controller.signal.aborted) return;
        setState({ status: 'error', message: 'Couldn’t load your favourites.' });
      }
    }

    loadFavourites();
    return () => controller.abort();
  }, [attempt]);

  if (state.status === 'loading') {
    return <p role="status">Loading your favourites…</p>;
  }

  if (state.status === 'signed-out') {
    return (
      <p role="alert">
        Please <Link className="font-semibold underline" href="/login">log in again</Link> to
        see your favourites.
      </p>
    );
  }

  if (state.status === 'error') {
    return (
      <div className="flex flex-wrap items-center gap-4">
        <p role="alert">{state.message}</p>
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
    );
  }

  const { recipes, unavailableCount } = state;
  return (
    <>
      {unavailableCount > 0 && (
        <p role="status" className="mb-5 text-[#405e54]">
          Some saved recipes are currently unavailable.
        </p>
      )}
      {(recipes.length > 0 || unavailableCount === 0) && (
        <RecipeCollection
          recipes={recipes}
          emptyTitle="No favourites yet"
          emptyMessage="Save the seafood recipes you love and they’ll be here next time you’re ready to cook."
          linkLabel="Explore recipes"
        />
      )}
    </>
  );
}
