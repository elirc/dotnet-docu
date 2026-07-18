import { useMemo, useState } from 'react';
import type { User } from '../../api/types';
import { sessionStore } from '../../api/client';
import { AuthContext, type AuthContextValue } from './authContextValue';

const USER_KEY = 'netdocu.user';

function readUser() {
  const raw = localStorage.getItem(USER_KEY);
  return raw ? (JSON.parse(raw) as User) : null;
}

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(() => (sessionStore.getToken() ? readUser() : null));

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      isAuthenticated: Boolean(user && sessionStore.getToken()),
      completeAuth: (response) => {
        sessionStore.setToken(response.token);
        localStorage.setItem(USER_KEY, JSON.stringify(response.user));
        setUser(response.user);
      },
      logout: () => {
        sessionStore.clear();
        localStorage.removeItem(USER_KEY);
        setUser(null);
      },
    }),
    [user],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
