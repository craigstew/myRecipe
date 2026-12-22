'use client';

import { MotionConfig, motion } from 'motion/react';
import { redirect } from 'next/navigation';
import { useState, type KeyboardEvent } from 'react';
import { useAuth } from '../hooks/useAuth';
import FavouritesTab from './components/FavouritesTab';
import RecipeCollection from './components/RecipeCollection';

const tabs = [
  {
    id: 'favourites',
    label: 'Favourites',
    icon: 'M12 21 3.7 12.8C-1.4 7.5 6.1.1 11.3 5.3l.7.7.7-.7c5.2-5.2 12.7 2.2 7.6 7.5Z',
    content: <FavouritesTab />,
  },
  {
    id: 'my-recipes',
    label: 'My recipes',
    icon: 'M12 6Q7 3 2 5v14q5-2 10 1 5-3 10-1V5q-5-2-10 1v14',
    content: (
      <RecipeCollection
        recipes={[]}
        emptyTitle="No recipes yet"
        emptyMessage="Recipes you create will appear here. Browse the collection for inspiration."
        linkLabel="Find inspiration"
      />
    ),
  },
] as const;

type TabType = (typeof tabs)[number]['id'];

export default function Me() {
  const { user, isLoading } = useAuth();
  const [tab, setTab] = useState<TabType>('favourites');

  function handleTabKey(event: KeyboardEvent<HTMLButtonElement>) {
    let next: TabType;
    switch (event.key) {
      case 'ArrowLeft':
      case 'ArrowRight':
        next = tab === 'favourites' ? 'my-recipes' : 'favourites';
        break;
      case 'Home':
        next = 'favourites';
        break;
      case 'End':
        next = 'my-recipes';
        break;
      default:
        return;
    }
    event.preventDefault();
    setTab(next);
    document.getElementById(`tab-${next}`)?.focus();
  }

  if (isLoading) {
    return (
      <main className="mx-auto w-full max-w-7xl px-5 py-10 sm:px-8 sm:py-14">
        <span role="status" className="sr-only">Loading your cookbook…</span>
        <div className="motion-safe:animate-pulse">
          <div className="h-12 w-64 rounded-xl bg-[#dfebe4]" />
          <div className="mt-10 h-8 w-56 rounded-lg bg-[#dfebe4]" />
          <div className="mt-10 h-96 rounded-3xl bg-[#e6f0ea]" />
        </div>
      </main>
    );
  }

  if (!user) {
    redirect('/login');
  }

  return (
    <main key={user.userId} className="mx-auto w-full max-w-7xl flex-1 px-5 py-10 sm:px-8 sm:py-14">
      <h1 className="text-4xl font-bold tracking-tight sm:text-6xl">My cookbook</h1>

      <MotionConfig reducedMotion="user">
        <div
          role="tablist"
          aria-label="Recipe collections"
          className="mt-6 flex gap-5 border-b border-[#cbdcd3] sm:mt-9 sm:gap-9"
        >
          {tabs.map(({ id, label, icon }) => (
            <button
              key={id}
              type="button"
              role="tab"
              id={`tab-${id}`}
              aria-controls={`panel-${id}`}
              aria-selected={tab === id}
              tabIndex={tab === id ? 0 : -1}
              onClick={() => setTab(id)}
              onKeyDown={handleTabKey}
              className="relative flex min-h-12 cursor-pointer items-center gap-2 py-4 text-sm font-semibold text-[#526962] transition-colors hover:text-[#164a3d] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657] aria-selected:text-[#146657] sm:gap-2.5 sm:text-lg"
            >
              <svg
                aria-hidden="true"
                viewBox="0 0 24 24"
                className="size-5 sm:size-6"
                fill="none"
                stroke="currentColor"
                strokeWidth="2"
                strokeLinejoin="round"
              >
                <path d={icon} />
              </svg>
              {label}
              {tab === id && (
                <motion.span
                  layoutId="cookbook-underline"
                  transition={{ type: 'spring', stiffness: 400, damping: 36 }}
                  className="absolute inset-x-0 -bottom-px h-[3px] rounded-full bg-[#146657]"
                />
              )}
            </button>
          ))}
        </div>

        {tabs.map(({ id, content }) => (
          <section
            key={id}
            role="tabpanel"
            id={`panel-${id}`}
            aria-labelledby={`tab-${id}`}
            hidden={tab !== id}
            className="mt-6 sm:mt-8"
          >
            {tab === id && content}
          </section>
        ))}
      </MotionConfig>
    </main>
  );
}
