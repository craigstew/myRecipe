'use client';

import { MotionConfig, motion, useReducedMotion } from 'motion/react';
import { useEffect, useId, useRef, useState } from 'react';
import { GoArrowLeft, GoArrowRight } from 'react-icons/go';
import Link from 'next/link';
import HomeRecipeComponent, { type HomeRecipe } from './HomeRecipeComponent';

const arrowClassName =
  'grid size-11 shrink-0 place-items-center rounded-full border border-[#cbdcd3] bg-white text-xl text-[#174c40] transition-colors hover:enabled:border-[#174c40] hover:enabled:bg-[#edf6f0] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-35';

export default function HomeRecipeCarousel({
  title,
  category,
  recipes,
}: {
  title: string;
  category: string;
  recipes: readonly HomeRecipe[];
}) {
  const viewportRef = useRef<HTMLUListElement>(null);
  const headingId = useId();
  const viewportId = useId();
  const reduceMotion = useReducedMotion();
  const [canGoBack, setCanGoBack] = useState(false);
  const [canGoForward, setCanGoForward] = useState(false);

  useEffect(() => {
    const viewport = viewportRef.current;
    if (!viewport) return;

    const updateButtons = () => {
      const end = viewport.scrollWidth - viewport.clientWidth;
      setCanGoBack(viewport.scrollLeft > 1);
      setCanGoForward(viewport.scrollLeft < end - 1);
    };

    const observer = new ResizeObserver(updateButtons);
    observer.observe(viewport);
    viewport.addEventListener('scroll', updateButtons, { passive: true });
    updateButtons();

    return () => {
      observer.disconnect();
      viewport.removeEventListener('scroll', updateButtons);
    };
  }, [recipes.length]);

  function scrollRecipes(direction: -1 | 1) {
    const viewport = viewportRef.current;
    const firstCard = viewport?.firstElementChild;
    if (!viewport || !firstCard) return;

    const gap = parseFloat(getComputedStyle(viewport).columnGap);
    const step = firstCard.getBoundingClientRect().width + gap;

    viewport.scrollBy({
      left: direction * step,
      behavior: reduceMotion ? 'auto' : 'smooth',
    });
  }

  return (
    <MotionConfig reducedMotion="user">
      <section
        aria-labelledby={headingId}
        className="border-t border-[#dce7e1] pt-7 sm:pt-9"
      >
        <div className="mb-5 flex flex-wrap items-center justify-between gap-4 sm:mb-6">
          <h2 id={headingId} className="text-xl font-semibold tracking-tight sm:text-3xl">
            {title}
          </h2>

          {recipes.length > 1 && (
            <div className="ml-auto flex items-center gap-2">
              <motion.button
                type="button"
                aria-label={`Previous recipes in ${title}`}
                aria-controls={viewportId}
                disabled={!canGoBack}
                onClick={() => scrollRecipes(-1)}
                whileTap={{ scale: 0.92 }}
                className={arrowClassName}
              >
                <GoArrowLeft aria-hidden="true" />
              </motion.button>
              <motion.button
                type="button"
                aria-label={`Next recipes in ${title}`}
                aria-controls={viewportId}
                disabled={!canGoForward}
                onClick={() => scrollRecipes(1)}
                whileTap={{ scale: 0.92 }}
                className={arrowClassName}
              >
                <GoArrowRight aria-hidden="true" />
              </motion.button>
            </div>
          )}
        </div>

        {recipes.length > 0 ? (
          <ul
            ref={viewportRef}
            id={viewportId}
            aria-labelledby={headingId}
            tabIndex={canGoBack || canGoForward ? 0 : undefined}
            className="grid snap-x snap-mandatory auto-cols-[84%] grid-flow-col gap-4 overflow-x-auto overscroll-x-contain rounded-3xl pb-3 [scrollbar-width:none] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657] sm:auto-cols-[calc((100%_-_1rem)/2)] lg:auto-cols-[calc((100%_-_2rem)/3)]"
          >
            {recipes.map((recipe) => (
              <li
                key={recipe.id}
                className="min-w-0 snap-start"
              >
                <HomeRecipeComponent {...recipe} />
              </li>
            ))}
          </ul>
        ) : (
          <p className="text-[#4b615a]">No recipes available.</p>
        )}
        <div className="mt-3 flex justify-end">
          <Link
            href={`/recipes?category=${encodeURIComponent(category)}`}
            className="inline-flex min-h-11 items-center justify-center rounded-xl bg-[#146657] px-5 py-3 text-center font-semibold text-white transition-colors hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
          >
            {category === 'all' ? 'View all recipes' : `View all ${category} recipes`}
          </Link>
        </div>
      </section>
    </MotionConfig>
  );
}
