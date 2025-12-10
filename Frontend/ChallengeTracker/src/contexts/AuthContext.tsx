import { createContext, useContext, useState, type ReactNode } from 'react';
import { apiFetch } from '../utils/api';

type User = { id: number; displayName: string; email: string } | null;

type AuthContextType = {
  user: User;
  token: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (displayName: string, email: string, password: string) => Promise<void>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem('token'));
  const [user, setUser] = useState<User>(() => {
    const raw = localStorage.getItem('user');
    return raw ? JSON.parse(raw) : null;
  });

  async function login(email: string, password: string) {
    const resp = await apiFetch('/auth/login', { method: 'POST', body: JSON.stringify({ email, password }), unauthenticated: true });
    // backend returns PascalCase DTOs (Token, UserId, DisplayName, Email)
    const token = resp?.token || resp?.Token || null;
    const userId = resp?.userId || resp?.UserId || null;
    const displayName = resp?.displayName || resp?.DisplayName || '';
    const userEmail = resp?.email || resp?.Email || email;

    setToken(token);
    setUser(userId ? { id: userId, displayName, email: userEmail } : null);
    if (token) localStorage.setItem('token', token);
    if (userId) localStorage.setItem('user', JSON.stringify({ id: userId, displayName, email: userEmail }));
  }

  async function register(displayName: string, email: string, password: string) {
    // call backend register then login on success
    await apiFetch('/auth/register', { method: 'POST', body: JSON.stringify({ displayName, email, password }), unauthenticated: true });
    // auto-login after successful registration
    await login(email, password);
  }

  function logout() {
    setToken(null);
    setUser(null);
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }

  return (
    <AuthContext.Provider value={{ user, token, login, register, logout }}>{children}</AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
