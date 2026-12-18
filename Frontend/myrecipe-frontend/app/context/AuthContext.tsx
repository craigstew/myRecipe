'use client';

import { createContext, useEffect, useState, type ReactNode } from 'react';
import { deleteSession, getSession, sessionKey, setSession } from '@/app/lib/session';
import type { AuthResponse, User } from '@/app/types/auth';

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  signIn: (response: AuthResponse) => boolean;
  signOut: () => void;
}

export const AuthContext = createContext<AuthContextType | null>(null);

function readSession() {
  try {
    return getSession();
  } catch {
    // Browsers can block access to localStorage.
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  // undefined while hydrating, null when signed out.
  const [session, setCurrentSession] = useState<ReturnType<typeof getSession>>();

  useEffect(() => {
    function restoreSession(event?: StorageEvent | Event) {
      if (event instanceof StorageEvent && event.key && event.key !== sessionKey) return;
      setCurrentSession(readSession());
    }

    restoreSession();
    window.addEventListener('storage', restoreSession);
    window.addEventListener('pageshow', restoreSession);
    window.addEventListener('focus', restoreSession);
    return () => {
      window.removeEventListener('storage', restoreSession);
      window.removeEventListener('pageshow', restoreSession);
      window.removeEventListener('focus', restoreSession);
    };
  }, []);

  useEffect(() => {
    if (!session) return;
    const timer = window.setTimeout(() => {
      setCurrentSession(readSession());
    }, Math.min(session.expiresAt - Date.now(), 2_147_483_647));
    return () => window.clearTimeout(timer);
  }, [session]);

  function signIn(response: AuthResponse) {
    const nextSession = setSession(response);
    if (!nextSession) return false;
    setCurrentSession(nextSession);
    return true;
  }

  function signOut() {
    deleteSession();
    setCurrentSession(null);
  }

  return (
    <AuthContext.Provider
      value={{
        user: session?.user ?? null,
        isAuthenticated: Boolean(session),
        isLoading: session === undefined,
        signIn,
        signOut,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
