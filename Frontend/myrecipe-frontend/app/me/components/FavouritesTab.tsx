import Link from 'next/link';
import { useEffect, useState } from 'react';
import { useAuth } from '@/app/hooks/useAuth';
import { getFavourites, type FavouritesResult } from '../getFavourites';
import { updateFavourite } from '@/app/lib/updateFavourite';
import RecipeCollection from './RecipeCollection';

type FavouritesState = { status: 'loading' } | FavouritesResult;

export default function FavouritesTab() {
  const { user } = useAuth();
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

  async function handleRemove(recipeId: string) {
    if (!user) return;
    const result = await updateFavourite(recipeId, user.userId, 'DELETE');
    if (result === 'signed-out') {
      setState({ status: 'signed-out' });
      return;
    }

    setState((current) => {
      if (current.status !== 'ready') return current;
      return {
        ...current,
        recipes: current.recipes.filter((recipe) => recipe.id !== recipeId),
      };
    });
  }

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
          renderAction={(recipe) => (
            <RemoveFavouriteButton title={recipe.title} onRemove={() => handleRemove(recipe.id)} />
          )}
          emptyTitle="No favourites yet"
          emptyMessage="Save the seafood recipes you love and they’ll be here next time you’re ready to cook."
          linkLabel="Explore recipes"
        />
      )}
    </>
  );
}

function RemoveFavouriteButton({
  title,
  onRemove,
}: {
  title: string;
  onRemove: () => Promise<void>;
}) {
  const [status, setStatus] = useState<'idle' | 'removing' | 'error'>('idle');
  const pending = status === 'removing';

  async function handleClick() {
    setStatus('removing');
    try {
      await onRemove();
    } catch {
      setStatus('error');
    }
  }

  return (
    <>
      <button
        type="button"
        aria-label={`Remove ${title} from favourites`}
        disabled={pending}
        onClick={handleClick}
        className="absolute top-3 right-3 inline-flex min-h-11 cursor-pointer items-center gap-2 rounded-full bg-white px-4 text-sm font-semibold text-[#164a3d] shadow-sm transition-colors hover:bg-[#fff1ed] hover:text-[#922d23] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164a3d] disabled:cursor-wait disabled:text-[#526962]"
      >
        <svg
          aria-hidden="true"
          viewBox="0 0 24 24"
          className="size-4"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
        >
          <path d="m6 6 12 12M18 6 6 18" />
        </svg>
        {pending ? 'Removing…' : 'Remove'}
      </button>
      {status === 'error' && (
        <p role="alert" className="mt-2 text-sm text-[#922d23]">
          Couldn’t remove {title} from favourites. Please try again.
        </p>
      )}
    </>
  );
}
