'use client';

export default function RecipesError({ retry }: { retry: () => void }) {
  return (
    <main className="flex-1 px-5 py-16 text-center">
      <h1 role="alert" className="text-3xl font-bold">We couldn’t load the recipes</h1>
      <button
        type="button"
        onClick={retry}
        className="mt-6 rounded-xl bg-[#146657] px-6 py-3 font-semibold text-white hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2"
      >
        Try again
      </button>
    </main>
  );
}
