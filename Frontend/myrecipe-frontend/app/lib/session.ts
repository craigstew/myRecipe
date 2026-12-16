import 'server-only';

import { cookies } from 'next/headers';
import type { User } from '@/app/types/auth';

export async function setSession(token: string) {
  const cookieStore = await cookies();

  cookieStore.set('token', token, {
    httpOnly: true,
    secure: process.env.NODE_ENV === 'production',
    sameSite: 'strict',
    path: '/',
    maxAge: 60 * 60,
  });
}

export async function getSession() {
  const cookieStore = await cookies();

  return cookieStore.get('token')?.value;
}

export async function deleteSession() {
  const cookieStore = await cookies();

  cookieStore.delete('token');
}

export async function getCurrentUser(): Promise<User | null> {
  const token = await getSession();

  if (!token) return null;

  try {
    const response = await fetch(`${process.env.API_BASE_URL}/api/auth/me`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
      cache: 'no-store',
    });

    if (!response.ok) return null;

    const user = await response.json();

    return {
      name: user.name,
      email: user.email,
    };
  } catch {
    return null;
  }
}
