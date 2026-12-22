import { getSession } from '@/app/lib/session';

export async function updateFavourite(recipeId: string, userId: number, method: 'POST' | 'DELETE') {
  const session = getSession();
  if (!session || session.user.userId !== userId) return 'signed-out';

  const response = await fetch(`/api/favourites?recipeId=${encodeURIComponent(recipeId)}`, {
    method,
    headers: { Authorization: `Bearer ${session.bearerToken}` },
  });

  if (response.status === 401) return 'signed-out';
  if (!response.ok) throw new Error(`Favourites API returned ${response.status}`);
  return 'updated';
}
