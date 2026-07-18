import { createContext } from 'react';
import type { AuthResponse, User } from '../../api/types';

export type AuthContextValue = {
  user: User | null;
  isAuthenticated: boolean;
  completeAuth: (response: AuthResponse) => void;
  logout: () => void;
};

export const AuthContext = createContext<AuthContextValue | null>(null);
