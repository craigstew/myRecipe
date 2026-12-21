'use client';

import { MotionConfig } from 'motion/react';
import { useSearchParams } from 'next/navigation';
import { useState, useTransition } from 'react';
import { GoSearch } from 'react-icons/go';
import HomeRecipeComponent from '../components/HomeRecipeComponent';
import { exploreRecipes, type Recipe } from './recipeList';

const fieldClass =
  'h-12 min-w-0 rounded-xl border border-[#cbdcd3] bg-white px-4 text-base focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657]';

export default function RecipeExplorer({ recipes }: { recipes: Recipe[] }) {
  const params = useSearchParams();
  const [search, setSearch] = useState(params.get('q') ?? '');
  const [pending, startTransition] = useTransition();
  const cuisines = [...new Set(recipes.map((recipe) => recipe.cuisine).filter(Boolean))].sort();
  const cuisine = params.get('cuisine') ?? '';
  const descending = params.get('sort') === 'desc';
  const { visible, total, page } = exploreRecipes(recipes, params);

  function update(key: 'q' | 'sort' | 'cuisine' | 'page', value: string) {
    const url = new URL(window.location.href);
    if (key !== 'page') url.searchParams.delete('page');
    if (value) url.searchParams.set(key, value);
    else url.searchParams.delete(key);
    window.history.replaceState(null, '', url);
  }

  function clearFilters() {
    setSearch('');
    window.history.replaceState(null, '', window.location.pathname);
  }

  return (
    <MotionConfig reducedMotion="user">
      <div role="search" className="grid grid-cols-2 gap-3 md:grid-cols-[1fr_12rem_11rem]">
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
          value={descending ? 'desc' : ''}
          onChange={(event) => update('sort', event.target.value)}
        >
          <option value="">Name A–Z</option>
          <option value="desc">Name Z–A</option>
        </select>
      </div>

      <section aria-labelledby="results-heading" className="mt-8 border-t border-[#dce7e1] pt-6">
        <div className="mb-5 flex flex-wrap items-center justify-between gap-2">
          <h2 id="results-heading" className="text-2xl font-semibold tracking-tight">
            Seafood recipes
          </h2>
          <div className="flex flex-wrap items-center gap-4 text-sm text-[#4b615a]">
            <p role="status">Showing {visible.length} of {total}</p>
            {(search || cuisine || descending) && (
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
          <ul id="recipes" aria-busy={pending} className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {visible.map((recipe) => (
              <li className="min-w-0" key={recipe.id}>
                <HomeRecipeComponent {...recipe} />
              </li>
            ))}
          </ul>
        )}
        {visible.length < total && (
          <button
            type="button"
            aria-controls="recipes"
            disabled={pending}
            onClick={() => startTransition(() => update('page', String(page + 1)))}
            className="mx-auto mt-8 block min-h-12 rounded-xl bg-[#146657] px-7 py-3 font-semibold text-white hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 disabled:opacity-60"
          >
            {pending ? 'Loading…' : 'Show More'}
          </button>
        )}
      </section>
    </MotionConfig>
  );
}
