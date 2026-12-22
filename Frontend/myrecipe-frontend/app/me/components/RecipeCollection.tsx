import Image from 'next/image';
import Link from 'next/link';
import type { ReactNode } from 'react';
import HomeRecipeComponent, { type HomeRecipe } from '../../components/HomeRecipeComponent';
import cookbook from '../cookbook.webp';

interface RecipeCollectionProps {
  recipes: HomeRecipe[];
  emptyTitle: string;
  emptyMessage: string;
  linkLabel: string;
  renderAction?: (recipe: HomeRecipe) => ReactNode;
}

export default function RecipeCollection({
  recipes,
  emptyTitle,
  emptyMessage,
  linkLabel,
  renderAction,
}: RecipeCollectionProps) {
  if (recipes.length > 0) {
    return (
      <ul className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
        {recipes.map((recipe) => (
          <li key={recipe.id} className="relative flex min-w-0 flex-col">
            <HomeRecipeComponent {...recipe} />
            {renderAction?.(recipe)}
          </li>
        ))}
      </ul>
    );
  }

  return (
    <div className="grid items-center gap-7 rounded-3xl bg-[#e4f1e9] px-6 py-10 text-center sm:px-12 md:grid-cols-2 md:gap-10 md:py-14 md:text-left lg:px-20 lg:py-16">
      <Image
        src={cookbook}
        alt=""
        sizes="(min-width: 1024px) 432px, (min-width: 768px) 40vw, 248px"
        className="mx-auto h-auto w-full max-w-62 md:order-last md:max-w-md"
      />
      <div>
        <h2 className="text-2xl font-semibold tracking-tight text-[#164a3d] sm:text-3xl lg:text-4xl">
          {emptyTitle}
        </h2>
        <p className="mx-auto mt-3 max-w-sm text-base leading-relaxed text-pretty text-[#405e54] md:mx-0 lg:text-lg">
          {emptyMessage}
        </p>
        <Link
          href="/recipes"
          className="group mt-6 inline-flex min-h-12 items-center justify-center gap-3 rounded-xl bg-[#164a3d] px-6 py-3 font-semibold text-white transition-colors hover:bg-[#103b31] focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-[#164a3d] motion-safe:active:scale-[0.98]"
        >
          {linkLabel}
          <svg
            aria-hidden="true"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            className="size-5 motion-safe:transition-transform motion-safe:group-hover:translate-x-1"
          >
            <path d="M4 12h16m-7-7 7 7-7 7" />
          </svg>
        </Link>
      </div>
    </div>
  );
}
