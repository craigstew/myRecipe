import { getSession } from '@/app/lib/session';

export async function removeFavourite(recipeId: string, userId: number) {
  const session = getSession();
  if (!session || session.user.userId !== userId) return 'signed-out';

  const response = await fetch(`/api/favourites?recipeId=${encodeURIComponent(recipeId)}`, {
    method: 'DELETE',
    headers: { Authorization: `Bearer ${session.bearerToken}` },
  });

  if (response.status === 401) return 'signed-out';
  if (!response.ok) throw new Error(`Favourites API returned ${response.status}`);
  return 'removed';
}
