import { useEffect, useMemo, useState } from 'react';
import { currentUser, login, logout, type CurrentUser } from './auth';
import { AuthContext, type AuthProviderProps } from './AuthContext';

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    currentUser().then(setUser).catch(() => setUser(null)).finally(() => setLoading(false));
  }, []);

  const value = useMemo(() => ({
    user,
    loading,
    signIn: async (email: string, password: string) => {
      const signedInUser = await loginAndLoad(email, password);
      setUser(signedInUser);
      return signedInUser;
    },
    signOut: async () => { await logout(); setUser(null); },
  }), [user, loading]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

async function loginAndLoad(email: string, password: string) {
  await login(email, password);
  return currentUser();
}
