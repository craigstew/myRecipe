import RecipeChat from './RecipeChat';

export const metadata = { title: 'AI Recipe Helper | myRecipe' };

export default function AiHelperPage() {
  return (
    <main className="mx-auto flex min-h-0 w-full max-w-[52rem] flex-1 flex-col px-5 sm:px-8">
      <RecipeChat />
    </main>
  );
}
