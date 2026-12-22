'use client';

import Link from 'next/link';
import { FaHeart } from 'react-icons/fa';
import { useAuth } from '../hooks/useAuth';

export default function HomeSignupCTA() {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading || isAuthenticated) return null;

  return (
    <section
      aria-labelledby="save-recipes-heading"
      className="flex flex-col gap-6 rounded-3xl bg-linear-to-br from-[#194e42] to-[#103b33] p-6 text-white sm:p-8 md:flex-row md:items-center md:justify-between lg:px-10 lg:py-9"
    >
      <div className="max-w-xl space-y-2">
        <h2
          id="save-recipes-heading"
          className="text-2xl leading-tight font-semibold tracking-tight sm:text-3xl"
        >
          Keep your best bites close.
        </h2>
        <p className="text-sm leading-relaxed text-[#d5ebe2] sm:text-base">
          Create a free account to save recipes and build your personal
          cookbook.
        </p>
      </div>
      <Link
        href="/signup"
        className="inline-flex min-h-12 w-full shrink-0 cursor-pointer items-center justify-center gap-2.5 rounded-xl bg-[#f4fbf7] px-5 py-3 text-center text-sm leading-snug font-semibold text-[#174c40] transition-colors hover:bg-[#e2f3e9] active:bg-[#d4ebe0] focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-white md:w-auto"
      >
        <FaHeart aria-hidden="true" className="size-4 shrink-0" />
        <span>Create my free account</span>
      </Link>
    </section>
  );
}
