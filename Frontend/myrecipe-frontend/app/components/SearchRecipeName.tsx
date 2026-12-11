'use client';

import { useState } from 'react';
import { GoSearch } from 'react-icons/go';

export default function SearchRecipeName() {
  const [search, setSearch] = useState('');

  const handleSearch = () => {
    console.log(search);
  };

  return (
    <form
      role="search"
      className="flex max-w-2xl flex-col gap-3 sm:flex-row"
      onSubmit={(event) => {
        event.preventDefault();
        handleSearch();
      }}
    >
      <input
        className="min-w-0 flex-1 rounded-xl border border-[#cbdcd3] bg-white px-4 py-3 text-base placeholder:text-[#526963] focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657]"
        aria-label="Search by recipe name"
        placeholder="Search by recipe name..."
        value={search}
        onChange={(event) => setSearch(event.target.value)}
      />
      <button
        type="submit"
        className="inline-flex min-h-12 cursor-pointer items-center justify-center gap-2 rounded-xl bg-[#146657] px-5 py-3 font-semibold text-white transition-colors hover:bg-[#104f43] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
      >
        <GoSearch aria-hidden="true" />
        Search
      </button>
    </form>
  );
}
