import { Suspense, type ReactNode } from 'react';
import { AuthProvider } from './context/AuthContext';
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

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="en" className={`${geistSans.variable} ${geistMono.variable}`}>
      <body className="flex min-h-full flex-col">
        <Suspense fallback={<SiteHeaderFallback />}>
          <AuthProvider>
            <SiteHeader />
            {children}
          </AuthProvider>
        </Suspense>
      </body>
    </html>
  );
}
