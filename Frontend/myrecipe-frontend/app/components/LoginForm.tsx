'use client';

import { useState } from "react";

export default function LoginForm(){
    const [showPassword, setShowPassword] = useState(false);
    const [message, setMessage] = useState("");

    const handleSubmit = (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    setMessage("Login is not connected yet. Please try again once authentication is available.");
  };


    return (
    <div className="w-full max-w-md rounded-[1.75rem] border border-[#e0e9e2] bg-white p-6 shadow-[0_12px_40px_-30px_rgba(23,45,41,0.3)] sm:p-8">
      <div className="mb-8 text-center">
        <h1 className="text-3xl font-bold tracking-tight text-[#173c33]">
          Welcome back
        </h1>
        <p className="mt-2 text-sm leading-relaxed text-[#52665d]">
          Sign in to access your account.
        </p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-5">
        {/* Email */}
        <div>
          <label
            htmlFor="email"
            className="mb-2 block text-sm font-semibold text-[#245b4d]"
          >
            Email address
          </label>

          <input
            id="email"
            name="email"
            type="email"
            autoComplete="email"
            placeholder="you@example.com"
            required
            className="min-h-12 w-full rounded-xl border border-[#cbdcd3] bg-white px-4 py-3 text-[#172d29] placeholder:text-[#718078] outline-none transition focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
          />
        </div>

        {/* Password */}
        <div>
          <label
            htmlFor="password"
            className="mb-2 block text-sm font-semibold text-[#245b4d]"
          >
            Password
          </label>

          <div className="relative">
            <input
              id="password"
              name="password"
              type={showPassword ? "text" : "password"}
              autoComplete="current-password"
              placeholder="Enter your password"
              required
              className="min-h-12 w-full rounded-xl border border-[#cbdcd3] bg-white px-4 py-3 pr-20 text-[#172d29] placeholder:text-[#718078] outline-none transition focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
            />

            <button
              type="button"
              onClick={() => setShowPassword(!showPassword)}
              className="absolute right-3 top-1/2 -translate-y-1/2 rounded-sm text-sm font-semibold text-[#245b4d] hover:text-[#164A3D] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
              aria-label={showPassword ? "Hide password" : "Show password"}
            >
              {showPassword ? "Hide" : "Show"}
            </button>
          </div>
        </div>

        {/* Submit */}
        <button
          type="submit"
          className="min-h-12 w-full rounded-xl bg-[#164A3D] px-5 py-3 font-semibold text-white transition-colors hover:bg-[#103B31] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D]"
        >
          Log in
        </button>

        {/* Wireframe feedback */}
        {message && (
          <p
            role="status"
            aria-live="polite"
            className="rounded-xl border border-[#d8e5dc] bg-[#eaf3ec] p-3 text-sm leading-relaxed text-[#245b4d]"
          >
            {message}
          </p>
        )}
      </form>

      <div className="mt-6 text-center text-sm text-[#52665d]">
        Don&apos;t have an account?{" "}
        <span className="font-semibold text-[#146657]">
          Sign up
        </span>
      </div>
    </div>
  );
}

