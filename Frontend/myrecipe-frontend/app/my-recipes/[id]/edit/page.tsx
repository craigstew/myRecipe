import { Suspense } from 'react';
import { notFound } from 'next/navigation';
import RecipeForm from '../../RecipeForm';

interface EditMyRecipePageProps {
  params: Promise<{ id: string }>;
}

export default function EditMyRecipePage({ params }: EditMyRecipePageProps) {
  return (
    <Suspense
      fallback={
        <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12 sm:px-8" role="status">
          Loading recipe…
        </main>
      }
    >
      <EditRecipeContent params={params} />
    </Suspense>
  );
}

async function EditRecipeContent({
  params,
}: EditMyRecipePageProps) {
  const { id } = await params;
  if (!/^\d+$/.test(id)) notFound();

  return <RecipeForm key={id} recipeId={id} />;
}
