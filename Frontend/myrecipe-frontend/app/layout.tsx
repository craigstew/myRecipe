import { Suspense, type ReactNode } from 'react';
import { AuthProvider } from './context/AuthContext';
import { getCurrentUser } from './lib/session';
import type { Metadata } from 'next';
import { Geist, Geist_Mono } from 'next/font/google';
import SiteHeader, { SiteHeaderFallback } from './components/SiteHeader';
import './globals.css';

const geistSans = Geist({
  variable: '--font-geist-sans',
  subsets: ['latin'],
});

const geistMono = Geist_Mono({
  variable: '--font-geist-mono',
  subsets: ['latin'],
});

export const metadata: Metadata = {
  title: 'myRecipe',
  description: 'Find and save recipes with myRecipe.',
};

async function AuthWrapper({ children }: { children: ReactNode }) {
  const user = await getCurrentUser();

  return (
    <AuthProvider user={user}>
      <SiteHeader />
      {children}
    </AuthProvider>
  );
}

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="en">
      <body className="flex min-h-full flex-col">
        <Suspense fallback={<SiteHeaderFallback />}>
          <AuthWrapper>{children}</AuthWrapper>
        </Suspense>
      </body>
    </html>
  );
}
