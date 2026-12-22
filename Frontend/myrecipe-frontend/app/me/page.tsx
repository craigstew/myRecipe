import { Suspense } from 'react';
import MeClient from './MeClient';

interface MePageProps {
  searchParams: Promise<{ tab?: string }>;
}

export default function MePage({ searchParams }: MePageProps) {
  return (
    <Suspense
      fallback={
        <main className="mx-auto w-full max-w-7xl px-5 py-10 sm:px-8 sm:py-14" role="status">
          Loading your cookbook…
        </main>
      }
    >
      <MePageContent searchParams={searchParams} />
    </Suspense>
  );
}

async function MePageContent({ searchParams }: MePageProps) {
  const { tab } = await searchParams;
  const initialTab = tab === 'my-recipes' ? 'my-recipes' : 'favourites';
  return <MeClient key={initialTab} initialTab={initialTab} />;
}
