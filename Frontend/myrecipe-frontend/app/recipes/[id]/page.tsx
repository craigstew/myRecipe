import Image from 'next/image';
import Link from 'next/link';
import { notFound } from 'next/navigation';
import RecipeFavouriteButton from '../RecipeFavouriteButton';

type Recipe = {
  [key: string]: string | null;
  idMeal: string;
  strMeal: string;
  strMealThumb: string;
  strInstructions: string | null;
  strCategory: string | null;
  strArea: string | null;
};

function normalizeInstructionParagraphs(instructions: string | null): string[] {
  return (instructions ?? '')
    .replace(/\r\n?/g, '\n')
    // Only genuine blank-line breaks create timeline entries.
    .split(/\n[ \t]*\n+/)
    .map((paragraph) =>
      paragraph
        .replace(
          /(^|[.!?]\s+)(?:step\s*\d+\s*[:.)-]?\s*|(?:0?[1-9]|1\d|20)[.)]\s*)/gi,
          '$1',
        )
        .replace(/\s+/g, ' ')
        .trim(),
    )
    .filter(Boolean);
}

export default async function RecipePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;
  if (!/^\d+$/.test(id)) notFound();

  const baseUrl = process.env.API_BASE_URL;
  if (!baseUrl) throw new Error('API_BASE_URL is missing.');

  const response = await fetch(
    new URL(`/api/recipes/${encodeURIComponent(id)}`, baseUrl),
    { cache: 'no-store' },
  );

  if (response.status === 404) notFound();
  if (!response.ok) {
    throw new Error(`Recipe API returned ${response.status}.`);
  }

  const responseData: Recipe | Recipe[] | null = await response.json();
  const recipe = Array.isArray(responseData) ? responseData[0] : responseData;
  if (!recipe) notFound();

  const ingredients = Array.from({ length: 20 }, (_, index) => {
    const number = index + 1;

    return {
      ingredient: recipe[`strIngredient${number}`]?.trim() ?? '',
      measure: recipe[`strMeasure${number}`]?.trim() ?? '',
    };
  }).filter(({ ingredient }) => ingredient.length > 0);
  const instructionParagraphs = normalizeInstructionParagraphs(
    recipe.strInstructions,
  );

  return (
    <main className="relative flex-1 overflow-hidden bg-[#f5f8f5] text-[#172d29]">
      <div
        aria-hidden="true"
        className="pointer-events-none absolute inset-x-0 top-0 h-[34rem] bg-[radial-gradient(ellipse_at_top,_var(--tw-gradient-stops))] from-[#dfede4] via-[#f5f8f5] to-transparent"
      />
      <div className="relative mx-auto max-w-6xl px-5 py-7 sm:px-8 sm:py-10">
        <Link
          href="/recipes"
          className="group inline-flex min-h-11 items-center gap-2 rounded-full border border-[#d8e5dc] bg-white/80 px-4 text-sm font-semibold text-[#245b4d] shadow-sm transition hover:border-[#a9c8b7] hover:bg-white focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
        >
          <span
            aria-hidden="true"
            className="transition-transform group-hover:-translate-x-0.5"
          >
            &larr;
          </span>
          All recipes
        </Link>

        <article className="mt-7 sm:mt-9">
          <header className="grid items-center gap-7 md:grid-cols-[1.08fr_0.92fr] md:gap-10 lg:gap-14">
            <div className="group relative aspect-[4/3] overflow-hidden rounded-[2rem] bg-[#dfe9e1] shadow-[0_24px_70px_-35px_rgba(23,45,41,0.45)] md:aspect-[5/4]">
              <Image
                src={recipe.strMealThumb}
                alt={recipe.strMeal}
                fill
                sizes="(min-width: 1280px) 600px, (min-width: 768px) 52vw, 100vw"
                className="object-cover transition-transform duration-700 ease-out group-hover:scale-[1.035]"
                priority
              />
              {recipe.strCategory && (
                <span className="absolute bottom-4 left-4 rounded-full border border-white/60 bg-white/90 px-4 py-2 text-xs font-bold tracking-wide text-[#245b4d] shadow-sm backdrop-blur sm:bottom-5 sm:left-5">
                  {recipe.strCategory}
                </span>
              )}
            </div>

            <div className="flex flex-col items-start py-2 md:py-8">
              <p className="mb-3 text-xs font-bold tracking-[0.2em] text-[#35806b] uppercase">
                A little inspiration from the sea
              </p>
              <h1 className="max-w-xl text-4xl leading-[1.08] font-bold tracking-tight text-[#173c33] text-balance sm:text-5xl lg:text-6xl">
                {recipe.strMeal}
              </h1>
              <p className="mt-4 max-w-lg text-base leading-relaxed text-[#52665d] sm:text-lg">
                Your next recipe. Gather what you need and
                follow the steps below.
              </p>

              <div className="mt-6 flex w-full flex-wrap items-center gap-2">
                <span className="inline-flex min-h-11 items-center rounded-full bg-[#e5f0e8] px-4 text-sm font-semibold text-[#245b4d]">
                  {ingredients.length}{' '}
                  {ingredients.length === 1 ? 'ingredient' : 'ingredients'}
                </span>
                {recipe.strArea && (
                  <span className="inline-flex min-h-11 items-center rounded-full border border-[#d8e5dc] bg-white/75 px-4 text-sm font-medium text-[#52665d]">
                    {recipe.strArea}
                  </span>
                )}
                <RecipeFavouriteButton recipeId={recipe.idMeal} title={recipe.strMeal} />
              </div>
            </div>
          </header>

          <div className="mt-10 grid gap-5 lg:mt-14 lg:grid-cols-[0.85fr_1.15fr] lg:items-start lg:gap-6">
            <section
              aria-labelledby="ingredients-heading"
              className="rounded-[1.75rem] border border-[#e0e9e2] bg-white p-6 shadow-[0_12px_40px_-30px_rgba(23,45,41,0.3)] sm:p-8"
            >
              <div className="mb-6 flex items-end justify-between gap-4">
                <div>
                  <p className="mb-1 text-xs font-bold tracking-[0.16em] text-[#6b8c7c] uppercase">
                    Get ready
                  </p>
                  <h2
                    id="ingredients-heading"
                    className="text-2xl font-bold tracking-tight text-[#173c33]"
                  >
                    Ingredients
                  </h2>
                </div>
                <span className="grid size-10 shrink-0 place-items-center rounded-full bg-[#eaf3ec] text-sm font-bold text-[#27634f]">
                  {ingredients.length}
                </span>
              </div>

              {ingredients.length > 0 ? (
                <ul className="divide-y divide-[#edf1ed]">
                  {ingredients.map(({ ingredient, measure }, index) => (
                    <li
                      key={`${ingredient}-${index}`}
                      className="flex items-start justify-between gap-4 py-3.5 first:pt-0 last:pb-0"
                    >
                      <span className="flex min-w-0 items-start gap-3 text-sm leading-relaxed text-[#263d35] sm:text-base">
                        <span
                          aria-hidden="true"
                          className="mt-2 size-1.5 shrink-0 rounded-full bg-[#5b9b7c]"
                        />
                        {ingredient}
                      </span>
                      {measure && (
                        <span className="shrink-0 rounded-lg bg-[#f3f7f3] px-2.5 py-1 text-right text-xs leading-relaxed font-medium text-[#668073] sm:text-sm">
                          {measure}
                        </span>
                      )}
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="text-sm leading-relaxed text-[#52665d]">
                  Ingredients are not available for this recipe.
                </p>
              )}
            </section>

            <section
              aria-labelledby="instructions-heading"
              className="rounded-[1.75rem] bg-[#123D32] px-6 pt-6 pb-4 text-[#F3F1E9] shadow-[0_20px_55px_-35px_rgba(16,59,51,0.75)] sm:px-8 sm:pt-8 sm:pb-5"
            >
              <p className="mb-1 text-xs font-bold tracking-[0.16em] text-[#8EB99F] uppercase">
                Step by step
              </p>
              <h2
                id="instructions-heading"
                className="mb-8 text-2xl font-bold tracking-tight sm:text-3xl"
              >
                Let’s make it
              </h2>
              <div className="rounded-2xl border border-[#8EB99F]/15 bg-[#17483D]/60 px-4 pt-5 pb-2 sm:px-6 sm:pt-6 sm:pb-3">
                {instructionParagraphs.length === 1 ? (
                  <p className="max-w-[65ch] text-sm leading-7 text-[#F3F1E9] text-pretty sm:text-base sm:leading-8">
                    {instructionParagraphs[0]}
                  </p>
                ) : instructionParagraphs.length > 1 ? (
                  <ol
                    aria-label="Recipe instructions"
                    className="space-y-0"
                  >
                    {instructionParagraphs.map((paragraph, index) => (
                      <li
                        key={index}
                        className={`relative flex items-start gap-4 sm:gap-5 ${
                          index < instructionParagraphs.length - 1
                            ? 'pb-5 sm:pb-6'
                            : ''
                        }`}
                      >
                        {index < instructionParagraphs.length - 1 && (
                          <span
                            aria-hidden="true"
                            className="absolute top-10 bottom-0 left-5 w-px -translate-x-1/2 bg-[#8EB99F]/30"
                          />
                        )}
                        <span
                          aria-hidden="true"
                          className="relative z-10 grid size-10 shrink-0 place-items-center rounded-full bg-[#B9DCC4] text-sm font-bold tracking-wide text-[#123D32]"
                        >
                          {String(index + 1).padStart(2, '0')}
                        </span>
                        <p className="min-w-0 max-w-[65ch] pt-1 text-sm leading-7 text-[#F3F1E9] text-pretty sm:text-base sm:leading-8">
                          {paragraph}
                        </p>
                      </li>
                    ))}
                  </ol>
                ) : (
                  <p className="text-sm leading-7 text-[#8EB99F] sm:text-base">
                    Instructions are not available for this recipe.
                  </p>
                )}
              </div>
            </section>
          </div>
        </article>
      </div>
    </main>
  );
}
