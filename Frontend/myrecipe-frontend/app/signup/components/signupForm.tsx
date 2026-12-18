'use client';

import { useActionState } from 'react';
import { signUp } from '@/app/actions/auth';

const inputClassName =
  'mt-2 block min-h-12 w-full rounded-xl border border-[#cbdcd3] bg-white px-4 py-3 text-base font-normal text-[#172d29] placeholder:text-[#687d74] focus:border-[#146657] focus:outline-hidden focus:ring-1 focus:ring-[#146657]';

export default function SignupForm() {
  const [state, formAction, isLoading] = useActionState(signUp, {
    error: null,
  });

  return (
    <form action={formAction}>
      <fieldset
        disabled={isLoading}
        className="mt-6 grid gap-4 text-sm font-semibold text-[#23493e] sm:mt-8 sm:gap-5"
      >
        <legend className="sr-only">Account details</legend>

        <label>
          Full name
          <input
            type="text"
            name="name"
            autoComplete="name"
            placeholder="Your full name"
            className={inputClassName}
            required
          />
        </label>

        <label>
          Email address
          <input
            type="email"
            name="email"
            autoComplete="email"
            placeholder="you@example.com"
            className={inputClassName}
            required
          />
        </label>

        <label>
          Password
          <input
            type="password"
            name="password"
            autoComplete="new-password"
            placeholder="Create a password"
            className={inputClassName}
            required
          />
        </label>

        <label>
          Confirm password
          <input
            type="password"
            name="confirmPassword"
            autoComplete="new-password"
            placeholder="Repeat your password"
            className={inputClassName}
            required
          />
        </label>

        {state.error && (
          <p
            role="alert"
            className="text-sm text-red-700"
          >
            {state.error}
          </p>
        )}

        <button
          type="submit"
          disabled={isLoading}
          className="mt-2 min-h-13 cursor-pointer rounded-xl bg-[#146657] px-5 py-3 text-base font-semibold text-white hover:bg-[#104f43] disabled:cursor-not-allowed disabled:opacity-60"
        >
          {isLoading ? 'Creating account...' : 'Create my free account'}
        </button>
      </fieldset>
    </form>
  );
}
