import { useRouter } from 'next/navigation';
import { useEffect, useState } from 'react';
import { GoHeart, GoHeartFill } from 'react-icons/go';
import HomeRecipeComponent from '../components/HomeRecipeComponent';
import { getSession } from '../lib/session';
import { updateFavourite } from '../lib/updateFavourite';
import type { Recipe } from './recipeList';

type GridProps = { recipes: Recipe[]; userId?: number; pending: boolean };
type SaveStatus = 'saving' | 'saved' | 'error';

export default function RecipeGrid({ recipes, userId, pending }: GridProps) {
  const router = useRouter();
  const [status, setStatus] = useState<Partial<Record<string, SaveStatus>>>({});

  useEffect(() => {
    if (!userId) return;
    const controller = new AbortController();

    async function loadSavedIds() {
      const session = getSession();
      if (!session || session.user.userId !== userId) return;
      const response = await fetch(`/api/favourites?userId=${userId}&idsOnly`, {
        headers: { Authorization: `Bearer ${session.bearerToken}` },
        signal: controller.signal,
      });
      if (!response.ok) return;
      const ids: string[] = await response.json();
      const saved = Object.fromEntries(ids.map((id) => [id, 'saved' as const]));
      setStatus((current) => ({ ...current, ...saved }));
    }

    // Saving still works if the initial favourites lookup fails.
    loadSavedIds().catch(() => {});
    return () => controller.abort();
  }, [userId]);

  async function save(id: string) {
    if (!userId) return router.push('/login');
    setStatus((current) => ({ ...current, [id]: 'saving' }));
    try {
      const result = await updateFavourite(id, userId, 'POST');
      if (result === 'signed-out') return router.push('/login');
      setStatus((current) => ({ ...current, [id]: 'saved' }));
    } catch {
      setStatus((current) => ({ ...current, [id]: 'error' }));
    }
  }

  return (
    <ul id="recipes" aria-busy={pending} className="grid gap-5 sm:grid-cols-2 lg:grid-cols-5">
      {recipes.map((recipe) => {
        const state = status[recipe.id];
        const saved = state === 'saved';
        const Heart = saved ? GoHeartFill : GoHeart;
        const label = saved ? 'Saved to favourites' : 'Add to favourites';
        return (
          <li className="relative flex min-w-0 flex-col" key={recipe.id}>
            <HomeRecipeComponent {...recipe} />
            <button
              type="button"
              aria-label={`${label} — ${recipe.title}`}
              title={userId ? label : 'Log in to save recipes'}
              aria-busy={state === 'saving'}
              disabled={saved || state === 'saving'}
              onClick={() => save(recipe.id)}
              className="absolute top-3 right-3 grid size-11 cursor-pointer place-items-center rounded-full bg-white text-[#164a3d] shadow-sm hover:bg-[#fff1ed] disabled:cursor-default disabled:text-[#b43637] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164a3d] motion-safe:aria-busy:animate-pulse"
            >
              <Heart aria-hidden="true" className="size-5" />
            </button>
            {state === 'error' && (
              <p role="alert" className="mt-2 text-sm text-[#922d23]">Couldn’t save. Please try again.</p>
            )}
          </li>
        );
      })}
    </ul>
  );
}
