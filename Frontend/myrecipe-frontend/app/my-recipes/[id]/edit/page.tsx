import { notFound } from 'next/navigation';
import RecipeForm from '../../RecipeForm';

export default async function EditMyRecipePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;
  if (!/^\d+$/.test(id)) notFound();

  return <RecipeForm key={id} recipeId={id} />;
}
