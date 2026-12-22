'use client';

import { MotionConfig } from 'motion/react';
import { useRouter, useSearchParams } from 'next/navigation';
import { type FormEvent, useState, useTransition } from 'react';
import { GoSearch } from 'react-icons/go';
import { useAuth } from '../hooks/useAuth';
import RecipeGrid from './RecipeGrid';
import { exploreRecipes, RECIPE_CATEGORIES, type Recipe } from './recipeList';

const fieldClass =
  'h-12 min-w-0 rounded-xl border border-[#cbdcd3] bg-white px-4 text-base focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657]';
const visiblePageCount = 5;

export default function RecipeExplorer({
  recipes,
  totalPages,
}: {
  recipes: Recipe[];
  totalPages: number;
}) {
  const { user } = useAuth();
  const router = useRouter();
  const params = useSearchParams();
  const [search, setSearch] = useState(params.get('q') ?? '');
  const { visible, total, page } = exploreRecipes(recipes, params);
  const [pageInputState, setPageInputState] = useState({ page, value: String(page) });
  const [pending, startTransition] = useTransition();
  const cuisines = [...new Set(recipes.map((recipe) => recipe.cuisine).filter(Boolean))].sort();
  const category = RECIPE_CATEGORIES.find((option) => option === params.get('category')) ?? 'all';
  const cuisine = params.get('cuisine') ?? '';
  const sort = params.get('sort') ?? '';
  const pageInput = pageInputState.page === page ? pageInputState.value : String(page);
  const firstVisiblePage = Math.max(1, Math.min(page - 2, totalPages - visiblePageCount + 1));
  const lastVisiblePage = Math.min(totalPages, firstVisiblePage + visiblePageCount - 1);
  const pageNumbers = Array.from(
    { length: Math.max(0, lastVisiblePage - firstVisiblePage + 1) },
    (_, index) => firstVisiblePage + index,
  );

  function update(key: 'q' | 'sort' | 'cuisine' | 'category' | 'page', value: string) {
    const url = new URL(window.location.href);
    if (key !== 'page') url.searchParams.delete('page');
    if (value) url.searchParams.set(key, value);
    else url.searchParams.delete(key);
    if (key === 'category' || (key !== 'page' && page > 1)) router.replace(`${url.pathname}${url.search}`);
    else if (key === 'page') router.push(`${url.pathname}${url.search}`);
    else window.history.replaceState(null, '', url);
  }

  function clearFilters() {
    setSearch('');
    if (page > 1 || category !== 'all') router.replace(window.location.pathname);
    else window.history.replaceState(null, '', window.location.pathname);
  }

  function navigateToPage(targetPage: number) {
    setPageInputState({ page: targetPage, value: String(targetPage) });
    startTransition(() => update('page', String(targetPage)));
  }

  function submitPageInput(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const targetPage = Number(pageInput);
    if (Number.isSafeInteger(targetPage) && targetPage >= 1 && targetPage <= totalPages) {
      navigateToPage(targetPage);
    }
  }

  return (
    <MotionConfig reducedMotion="user">
      <div role="search" className="grid grid-cols-2 gap-3 md:grid-cols-[1fr_12rem_12rem_11rem]">
        <label className="relative col-span-2 flex min-w-0 items-center md:col-span-1">
          <GoSearch aria-hidden="true" className="absolute left-4 size-5 text-[#146657]" />
          <input
            type="search"
            aria-label="Search by recipe name"
            placeholder="Search by recipe name..."
            className={`${fieldClass} w-full pl-12 placeholder:text-[#526963]`}
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              update('q', event.target.value);
            }}
          />
        </label>
        <select
          aria-label="Category"
          className={fieldClass}
          value={category}
          onChange={(event) => update('category', event.target.value)}
        >
          {RECIPE_CATEGORIES.map((option) => (
            <option key={option} value={option}>
              {option === 'all' ? 'All categories' : option}
            </option>
          ))}
        </select>
        <select
          aria-label="Cuisine"
          className={fieldClass}
          value={cuisine}
          onChange={(event) => update('cuisine', event.target.value)}
        >
          <option value="">All cuisines</option>
          {cuisines.map((name) => <option key={name}>{name}</option>)}
        </select>
        <select
          aria-label="Sort by name"
          className={fieldClass}
          value={sort}
          onChange={(event) => update('sort', event.target.value)}
        >
          <option value="">Sort By</option>
          <option value="asc">Name A–Z</option>
          <option value="desc">Name Z–A</option>
        </select>
      </div>

      <section aria-labelledby="results-heading" className="mt-8 border-t border-[#dce7e1] pt-6">
        <div className="mb-5 flex flex-wrap items-center justify-between gap-2">
          <h2 id="results-heading" className="text-2xl font-semibold tracking-tight">
            All recipes
          </h2>
          <div className="flex flex-wrap items-center gap-4 text-sm text-[#4b615a]">
            <p
              role="status"
              aria-label={`Showing ${visible.length} of ${total} on page ${page}`}
              className="flex items-center gap-1"
            >
              Showing {visible.length} of {total} on page{' '}
              <select
                aria-label="Choose recipe page"
                value={page}
                disabled={pending}
                onChange={(event) => navigateToPage(Number(event.target.value))}
                className="min-h-8 cursor-pointer rounded-md border border-[#cbdcd3] bg-white px-2 font-semibold text-[#146657] focus-visible:outline-2"
              >
                {Array.from({ length: totalPages }, (_, index) => index + 1).map((pageNumber) => (
                  <option key={pageNumber} value={pageNumber}>{pageNumber}</option>
                ))}
              </select>
            </p>
            {(search || category !== 'all' || cuisine || sort) && (
              <button
                type="button"
                onClick={clearFilters}
                className="min-h-11 font-semibold text-[#146657] underline underline-offset-4 focus-visible:outline-2"
              >
                Clear filters
              </button>
            )}
          </div>
        </div>
        {total === 0 ? (
          <p className="rounded-3xl border border-[#dce7e1] bg-white px-6 py-12 text-center">
            No recipes found. Try another name or clear your filters.
          </p>
        ) : (
          <RecipeGrid key={user?.userId} userId={user?.userId} recipes={visible} pending={pending} />
        )}
        {totalPages > 1 && (
          <nav aria-label="Recipe pages" className="mt-8 flex flex-wrap justify-center gap-2">
            <button
              type="button"
              aria-label="Previous page"
              aria-controls="recipes"
              disabled={pending || page <= 1}
              onClick={() => navigateToPage(page - 1)}
              className="min-h-11 rounded-lg border border-[#146657] px-3 font-semibold text-[#146657] hover:bg-[#e8f1ed] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-50"
            >
              Previous
            </button>
            <button
              type="button"
              aria-label="First page"
              aria-controls="recipes"
              disabled={pending || page <= 1}
              onClick={() => navigateToPage(1)}
              className="min-h-11 min-w-11 rounded-lg border border-[#146657] px-3 font-semibold text-[#146657] hover:bg-[#e8f1ed] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-50"
            >
              {'<<'}
            </button>
            {pageNumbers.map((pageNumber) => (
              <button
                type="button"
                key={pageNumber}
                aria-label={`Page ${pageNumber}`}
                aria-current={pageNumber === page ? 'page' : undefined}
                aria-controls="recipes"
                disabled={pending || pageNumber === page}
                onClick={() => navigateToPage(pageNumber)}
                className="min-h-11 min-w-11 rounded-lg border border-[#146657] px-3 font-semibold text-[#146657] hover:bg-[#e8f1ed] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:bg-[#146657] disabled:text-white"
              >
                {pageNumber}
              </button>
            ))}
            <button
              type="button"
              aria-label="Last page"
              aria-controls="recipes"
              disabled={pending || page >= totalPages}
              onClick={() => navigateToPage(totalPages)}
              className="min-h-11 min-w-11 rounded-lg border border-[#146657] px-3 font-semibold text-[#146657] hover:bg-[#e8f1ed] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-50"
            >
              {'>>'}
            </button>
            <form onSubmit={submitPageInput}>
              <label className="sr-only" htmlFor="jump-to-recipe-page">Jump to page</label>
              <input
                id="jump-to-recipe-page"
                aria-label="Jump to page"
                type="number"
                min={1}
                max={totalPages}
                step={1}
                required
                value={pageInput}
                disabled={pending}
                onChange={(event) => setPageInputState({ page, value: event.target.value })}
                className="h-11 w-16 rounded-lg border border-[#cbdcd3] bg-white px-2 text-center font-semibold text-[#146657] focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657] disabled:opacity-50"
              />
            </form>
            <button
              type="button"
              aria-label="Next page"
              aria-controls="recipes"
              disabled={pending || page >= totalPages}
              onClick={() => navigateToPage(page + 1)}
              className="min-h-11 rounded-lg border border-[#146657] px-3 font-semibold text-[#146657] hover:bg-[#e8f1ed] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-50"
            >
              Next
            </button>
          </nav>
        )}
      </section>
    </MotionConfig>
  );
}
