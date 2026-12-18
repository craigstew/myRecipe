'use client';

import Link from 'next/link';
import { usePathname, useRouter } from 'next/navigation';
import { useState, type ReactNode } from 'react';
import { useAuth } from '../hooks/useAuth';

const navigationLinks = [
  { label: "Recipes", href: "/recipes" },
  { label: "Log in", href: "/login" },
  { label: "Sign up", href: "/signup" },
];

type HeaderContentProps = {
  pathname?: string;
  isMenuOpen: boolean;
  onToggleMenu?: () => void;
  onNavigate?: () => void;
};

function HeaderContent({
  pathname,
  isMenuOpen,
  onToggleMenu,
  onNavigate,
}: HeaderContentProps) {
  function isActive(href: string) {
    return pathname === href || (href === "/recipes" && pathname?.startsWith("/recipes/"));
  }

  return (
    <header className="sticky top-0 z-50 w-full border-b border-[#dce7e1] bg-[#f6f9f7]">
      <div className="flex w-full flex-wrap items-center justify-between gap-x-8 px-5 py-4 sm:px-8 lg:px-16">
        <Link
          href="/"
          className="rounded-sm text-3xl font-bold tracking-tight text-[#164A3D] focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-[#164A3D]"
        >
          myRecipe
        </Link>

        {onToggleMenu && (
          <button
            type="button"
            className="inline-flex min-h-11 min-w-11 items-center justify-center rounded-lg border border-[#cbdcd3] text-[#164A3D] hover:bg-[#E1EFE7] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D] md:hidden"
            aria-controls="primary-navigation"
            aria-expanded={isMenuOpen}
            aria-label={isMenuOpen ? "Close navigation menu" : "Open navigation menu"}
            onClick={onToggleMenu}
          >
            <svg
              aria-hidden="true"
              className="size-5"
              fill="none"
              viewBox="0 0 24 24"
              stroke="currentColor"
              strokeWidth="2"
            >
              {isMenuOpen ? (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  d="M6 6l12 12M18 6 6 18"
                />
              ) : (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  d="M4 6h16M4 12h16M4 18h16"
                />
              )}
            </svg>
          </button>
        )}

        <nav
          aria-label="Main navigation"
          id="primary-navigation"
          className={`${isMenuOpen ? "flex" : "hidden"} order-3 w-full flex-col gap-1 border-t border-[#dce7e1] pt-3 md:order-none md:flex md:w-auto md:flex-row md:items-center md:gap-6 md:border-0 md:pt-0`}
        >
          {navigationLinks.map(({ label, href }) => {
            const active = isActive(href);
            const className =
              href === "/signup"
                ? "bg-[#164A3D] text-white hover:bg-[#103B31] active:bg-[#0D332A]"
                : active
                  ? "bg-[#E1EFE7] text-[#164A3D]"
                  : "text-[#164A3D] hover:bg-[#edf6f0]";

            return (
              <Link
                key={href}
                href={href}
                aria-current={pathname === href ? "page" : undefined}
                onClick={onNavigate}
                className={`inline-flex min-h-12 w-full items-center justify-center rounded-lg px-4 py-3 text-base font-semibold transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D] md:w-auto md:px-7 md:text-lg ${className}`}
              >
                {label}
              </Link>
            );
          })}
        </nav>
      </div>
    </header>
  );
}

export function SiteHeaderFallback() {
  return (
    <HeaderFrame>
      <div
        aria-hidden="true"
        className="size-11 rounded-lg bg-[#e1efe7] motion-safe:animate-pulse md:h-12 md:w-32"
      />
    </HeaderFrame>
  );
}

export default function SiteHeader() {
  const pathname = usePathname();
  const router = useRouter();
  const { user, isAuthenticated, isLoading, signOut } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  if (isLoading) return <SiteHeaderFallback />;

  const navigationLinks = [
    { label: 'Recipes', href: '/' },
    ...(isAuthenticated ? [] : guestLinks),
  ];

  function isActive(href: string) {
    if (href === '/') {
      return (
        pathname === '/' ||
        pathname === '/recipes' ||
        pathname.startsWith('/recipes/')
      );
    }

    return pathname === href;
  }

  return (
    <HeaderFrame>
      <button
        type="button"
        className="inline-flex min-h-11 min-w-11 items-center justify-center rounded-lg border border-[#cbdcd3] text-[#164A3D] hover:bg-[#E1EFE7] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D] md:hidden"
        aria-controls="primary-navigation"
        aria-expanded={isMenuOpen}
        aria-label={
          isMenuOpen ? 'Close navigation menu' : 'Open navigation menu'
        }
        onClick={() => setIsMenuOpen((open) => !open)}
      >
        <svg
          aria-hidden="true"
          className="size-5"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          strokeWidth="2"
        >
          {isMenuOpen ? (
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M6 6l12 12M18 6 6 18"
            />
          ) : (
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M4 6h16M4 12h16M4 18h16"
            />
          )}
        </svg>
      </button>

      <nav
        aria-label="Main navigation"
        id="primary-navigation"
        className={`${isMenuOpen ? 'flex' : 'hidden'} order-3 w-full flex-col gap-1 border-t border-[#dce7e1] pt-3 md:order-none md:flex md:w-auto md:flex-row md:items-center md:gap-6 md:border-0 md:pt-0`}
      >
        {navigationLinks.map(({ label, href }) => {
          const active = isActive(href);
          const className =
            href === '/signup'
              ? 'bg-[#164A3D] text-white hover:bg-[#103B31] active:bg-[#0D332A]'
              : active
                ? 'bg-[#E1EFE7] text-[#164A3D]'
                : 'text-[#164A3D] hover:bg-[#edf6f0]';

          return (
            <Link
              key={href}
              href={href}
              aria-current={active ? 'page' : undefined}
              onClick={() => setIsMenuOpen(false)}
              className={`inline-flex min-h-12 w-full items-center justify-center rounded-lg px-4 py-3 text-base font-semibold transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D] md:w-auto md:px-7 md:text-lg ${className}`}
            >
              {label}
            </Link>
          );
        })}

        {isAuthenticated && (
          <>
            <span>Welcome, {user?.name}</span>

            <button
              type="button"
              onClick={() => {
                signOut();
                setIsMenuOpen(false);
                router.replace('/login');
              }}
              className="min-h-12 w-full cursor-pointer rounded-lg bg-[#164A3D] px-7 py-3 text-base font-semibold text-white hover:bg-[#103B31] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#164A3D] md:w-auto md:text-lg"
            >
              Log out
            </button>
          </>
        )}
      </nav>
    </HeaderFrame>
  );
}
