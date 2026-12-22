import { getSession } from './session';

export type DeleteUserRecipeResult = 'deleted' | 'signed-out' | 'not-found';

export async function deleteUserRecipe(
  recipeId: string,
): Promise<DeleteUserRecipeResult> {
  const session = getSession();
  if (!session) return 'signed-out';

  const response = await fetch(
    `/api/recipes/manage/${encodeURIComponent(recipeId)}?userId=${encodeURIComponent(session.user.userId)}`,
    {
      method: 'DELETE',
      headers: { Authorization: `Bearer ${session.bearerToken}` },
      cache: 'no-store',
    },
  );

  if (response.status === 401) return 'signed-out';
  if (response.status === 404) return 'not-found';
  if (!response.ok) {
    throw new Error(`Delete recipe API returned ${response.status}`);
  }

  return 'deleted';
}
