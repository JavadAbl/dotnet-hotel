import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { currentUser, login, logout, register, type CurrentUser } from './auth';

const AuthContext = createContext<{
  user: CurrentUser | null;
  loading: boolean;
  signIn: (email: string, password: string) => Promise<void>;
  signUp: (email: string, password: string) => Promise<void>;
  signOut: () => Promise<void>;
} | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    currentUser().then(setUser).catch(() => setUser(null)).finally(() => setLoading(false));
  }, []);

  const value = useMemo(() => ({
    user,
    loading,
    signIn: async (email: string, password: string) => setUser(await loginAndLoad(email, password)),
    signUp: async (email: string, password: string) => setUser(await registerAndLoad(email, password)),
    signOut: async () => { await logout(); setUser(null); },
  }), [user, loading]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

async function loginAndLoad(email: string, password: string) {
  await login(email, password);
  return currentUser();
}

async function registerAndLoad(email: string, password: string) {
  await register(email, password);
  return currentUser();
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
}
