'use client';

import { useRouter } from 'next/navigation';
import { useEffect, useState } from 'react';
import { GoStar, GoStarFill } from 'react-icons/go';
import { useAuth } from '../hooks/useAuth';
import { getSession } from '../lib/session';
import { updateFavourite } from '../lib/updateFavourite';

export default function RecipeFavouriteButton({
  recipeId,
  title,
}: {
  recipeId: string;
  title: string;
}) {
  const { user } = useAuth();
  const router = useRouter();
  const [saved, setSaved] = useState(false);
  const [pending, setPending] = useState(false);
  const [error, setError] = useState(false);

  useEffect(() => {
    if (!user) return;
    const controller = new AbortController();

    async function loadSavedState() {
      const session = getSession();
      if (!session || session.user.userId !== user.userId) return;
      const response = await fetch(`/api/favourites?userId=${user.userId}&idsOnly`, {
        headers: { Authorization: `Bearer ${session.bearerToken}` },
        signal: controller.signal,
      });
      if (!response.ok) return;
      const ids: string[] = await response.json();
      if (ids.includes(recipeId)) setSaved(true);
    }

    loadSavedState().catch(() => {});
    return () => controller.abort();
  }, [recipeId, user]);

  async function toggleFavourite() {
    if (!user) return router.push('/login');
    const method = saved ? 'DELETE' : 'POST';
    setPending(true);
    setError(false);
    try {
      const result = await updateFavourite(recipeId, user.userId, method);
      if (result === 'signed-out') {
        router.push('/login');
        return;
      }
      setSaved(method === 'POST');
    } catch {
      setError(true);
    } finally {
      setPending(false);
    }
  }

  const label = saved ? 'Remove from favourites' : 'Add to favourites';
  const Star = saved ? GoStarFill : GoStar;

  return (
    <div className="ml-auto">
      <button
        type="button"
        aria-label={`${label} — ${title}`}
        aria-pressed={saved}
        title={user ? label : 'Log in to save recipes'}
        aria-busy={pending}
        disabled={pending}
        onClick={toggleFavourite}
        className={`inline-flex min-h-11 cursor-pointer items-center gap-2 rounded-full border bg-white px-4 text-sm font-semibold shadow-sm transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657] disabled:cursor-wait motion-safe:aria-busy:animate-pulse ${
          saved
            ? 'border-[#e8c6c1] text-[#922d23] hover:bg-[#fff1ed]'
            : 'border-[#d8e5dc] text-[#245b4d] hover:border-[#a9c8b7] hover:bg-[#f4f8f4]'
        }`}
      >
        <Star aria-hidden="true" className="size-4" />
        {saved ? 'Favourited' : 'Favourite'}
      </button>
      {error && (
        <p role="alert" className="mt-2 text-sm text-[#922d23]">
          Couldn’t {saved ? 'remove' : 'save'} this favourite. Please try again.
        </p>
      )}
    </div>
  );
}
