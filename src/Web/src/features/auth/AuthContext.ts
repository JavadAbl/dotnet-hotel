import { createContext, useContext } from 'react';
import type { ReactNode } from 'react';
import type { CurrentUser } from './auth';

export type AuthContextValue = {
  user: CurrentUser | null;
  loading: boolean;
  signIn: (email: string, password: string) => Promise<CurrentUser>;
  signOut: () => Promise<void>;
};

export const AuthContext = createContext<AuthContextValue | null>(null);

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
}

export type AuthProviderProps = { children: ReactNode };
