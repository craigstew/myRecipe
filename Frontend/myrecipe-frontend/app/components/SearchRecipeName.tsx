'use client';

import Image from 'next/image';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useEffect, useId, useRef, useState, type KeyboardEvent } from 'react';
import { GoSearch } from 'react-icons/go';
import type { HomeRecipe } from './HomeRecipeComponent';

import { filterByTitle } from '../recipes/recipeList';

function recipeHref(recipe: HomeRecipe) {
  return recipe.href ?? `/recipes/${recipe.id}`;
}

export default function SearchRecipeName({
  recipes,
}: {
  recipes: readonly HomeRecipe[];
}) {
  const router = useRouter();
  const listId = useId();
  const inputRef = useRef<HTMLInputElement>(null);
  const activeLink = useRef<HTMLAnchorElement>(null);
  const [search, setSearch] = useState('');
  const [isOpen, setIsOpen] = useState(false);
  const [activeIndex, setActiveIndex] = useState(-1);

  const query = search.trim().toLowerCase();
  const showResults = isOpen && query.length > 0;
  const matches = query
    ? filterByTitle(recipes, query)
    : [];

  useEffect(() => {
    activeLink.current?.scrollIntoView({ block: 'nearest' });
  }, [activeIndex]);

  function closeResults() {
    setIsOpen(false);
    setActiveIndex(-1);
  }

  function handleKeyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.nativeEvent.isComposing) return;
    if (event.key === 'Escape' && showResults) {
      event.preventDefault();
      closeResults();
      return;
    }

    if (event.key !== 'ArrowDown' && event.key !== 'ArrowUp') return;
    if (!query) return;
    event.preventDefault();
    setIsOpen(true);
    if (!matches.length) return;

    if (event.key === 'ArrowDown') {
      setActiveIndex((activeIndex + 1) % matches.length);
    } else {
      setActiveIndex(activeIndex <= 0 ? matches.length - 1 : activeIndex - 1);
    }
  }

  function handleSearch() {
    inputRef.current?.focus();
    setIsOpen(true);
    if (!matches.length) return;

    // Let the user choose when several recipes match.
    if (activeIndex === -1 && matches.length > 1) {
      setActiveIndex(0);
      return;
    }
    const recipe = matches[activeIndex] ?? matches[0];
    closeResults();
    router.push(recipeHref(recipe));
  }

  return (
    <form
      role="search"
      className="relative flex w-full max-w-2xl flex-col gap-3 sm:flex-row"
      onBlur={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) closeResults();
      }}
      onSubmit={(event) => {
        event.preventDefault();
        handleSearch();
      }}
    >
      <input
        ref={inputRef}
        type="search"
        role="combobox"
        autoComplete="off"
        aria-autocomplete="list"
        aria-expanded={showResults}
        aria-controls={showResults ? listId : undefined}
        aria-activedescendant={
          activeIndex >= 0 ? `${listId}-${activeIndex}` : undefined
        }
        className="min-w-0 flex-1 rounded-xl border border-[#cbdcd3] bg-white px-4 py-3 text-base placeholder:text-[#526963] focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657]"
        aria-label="Search by recipe name"
        placeholder="Search by recipe name..."
        value={search}
        onFocus={() => setIsOpen(true)}
        onClick={() => setIsOpen(true)}
        onChange={(event) => {
          setSearch(event.target.value);
          setIsOpen(true);
          setActiveIndex(-1);
        }}
        onKeyDown={handleKeyDown}
      />
      <button
        type="submit"
        className="inline-flex min-h-12 cursor-pointer items-center justify-center gap-2 rounded-xl bg-[#146657] px-5 py-3 font-semibold text-white transition-colors hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
      >
        <GoSearch aria-hidden="true" />
        Search
      </button>

      <span role="status" className="sr-only">
        {showResults && `${matches.length} recipes found`}
      </span>
      {showResults && (
        <div
          className="absolute inset-x-0 top-full z-10 mt-2 rounded-2xl border border-[#cbdcd3] bg-white p-1.5 shadow-lg shadow-[#172d29]/10"
          onMouseDown={(event) => event.preventDefault()}
        >
          <ul
            key={query}
            id={listId}
            role="listbox"
            aria-label="Recipe suggestions"
            className="max-h-[min(20rem,40dvh)] overflow-y-auto overscroll-contain"
          >
            {matches.map((recipe, index) => (
              <li key={recipe.id} role="presentation">
                <Link
                  id={`${listId}-${index}`}
                  ref={index === activeIndex ? activeLink : null}
                  href={recipeHref(recipe)}
                  prefetch={false}
                  role="option"
                  aria-selected={index === activeIndex}
                  tabIndex={-1}
                  onClick={closeResults}
                  className="flex items-center gap-3 rounded-xl p-2 font-medium text-[#174c40] hover:bg-[#edf6f0] aria-selected:bg-[#e2f3e9]"
                >
                  <Image
                    src={recipe.imageSrc}
                    alt=""
                    width={48}
                    height={48}
                    className="size-12 shrink-0 rounded-lg object-cover"
                  />
                  {recipe.title}
                </Link>
              </li>
            ))}
          </ul>
          {!matches.length && (
            <p className="p-3 text-[#4b615a]">
              No recipes found. Try another name.
            </p>
          )}
        </div>
      )}
    </form>
  );
}
