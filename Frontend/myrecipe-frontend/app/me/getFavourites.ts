import { getSession } from '@/app/lib/session';
import type { HomeRecipe } from '@/app/components/HomeRecipeComponent';

export type FavouritesResult =
  | { status: 'signed-out' }
  | { status: 'error'; message: string }
  | { status: 'ready'; recipes: HomeRecipe[]; unavailableCount: number };

export async function getFavourites(signal: AbortSignal): Promise<FavouritesResult> {
  const session = getSession();
  if (!session) return { status: 'signed-out' };

  const response = await fetch(`/api/favourites?userId=${session.user.userId}`, {
    headers: { Authorization: `Bearer ${session.bearerToken}` },
    cache: 'no-store',
    signal,
  });

  if (response.status === 401) return { status: 'signed-out' };
  if (response.status === 403) {
    return { status: 'error', message: 'You can only view your own favourites.' };
  }
  if (!response.ok) throw new Error(`Favourites API returned ${response.status}`);

  const { recipes, unavailableCount } = await response.json();
  return { status: 'ready', recipes, unavailableCount };
}
