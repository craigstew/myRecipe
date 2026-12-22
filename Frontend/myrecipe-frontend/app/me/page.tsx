import MeClient from './MeClient';

interface MePageProps {
  searchParams: Promise<{ tab?: string }>;
}

export default async function MePage({ searchParams }: MePageProps) {
  const { tab } = await searchParams;
  const initialTab = tab === 'my-recipes' ? 'my-recipes' : 'favourites';
  return <MeClient key={initialTab} initialTab={initialTab} />;
}
