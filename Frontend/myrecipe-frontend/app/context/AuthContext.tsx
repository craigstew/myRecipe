'use client';

import { createContext, type ReactNode } from 'react';
import type { User } from '@/app/types/auth';

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
}

interface AuthProviderProps {
  children: ReactNode;
  user: User | null;
}

export const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children, user }: AuthProviderProps) {
  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: user !== null,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
