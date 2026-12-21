'use client';

import Link from 'next/link';

export default function Error({
  retry,
}: {
  error: unknown;
  retry: () => void;
}) {
  return (
    <main className="grid min-h-screen place-items-center bg-[#f5f8f5] px-5 py-10 text-[#172d29]">
      <div className="w-full max-w-lg rounded-[2rem] border border-[#e0e9e2] bg-white p-8 text-center shadow-[0_20px_60px_-40px_rgba(23,45,41,0.4)] sm:p-12">
        <span
          aria-hidden="true"
          className="mx-auto mb-5 grid size-14 place-items-center rounded-full bg-[#eaf3ec] text-2xl text-[#39765e]"
        >
          !
        </span>
        <h1 className="text-3xl font-bold tracking-tight text-[#173c33]">
          Couldn’t load this recipe
        </h1>
        <p className="mt-3 leading-relaxed text-[#52665d]">
          Something went wrong while loading the details. Please try again.
        </p>
        <div className="mt-7 flex flex-wrap justify-center gap-3">
          <button
            type="button"
            onClick={retry}
            className="inline-flex min-h-11 items-center justify-center rounded-full bg-[#17483d] px-5 text-sm font-semibold text-white transition hover:bg-[#216451] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
          >
            Try again
          </button>
          <Link
            href="/recipes"
            className="inline-flex min-h-11 items-center justify-center rounded-full border border-[#d8e5dc] bg-white px-5 text-sm font-semibold text-[#245b4d] transition hover:bg-[#f3f8f4] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
          >
            Back to recipes
          </Link>
        </div>
      </div>
    </main>
  );
}
