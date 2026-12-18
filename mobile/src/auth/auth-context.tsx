import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

import { api, type AuthResponse, type ExternalProvider, type AuthUser, type RegisterBusinessRequest, type RegisterCustomerRequest, type Role } from '@/api';
import { setAuthToken, setUnauthorizedHandler } from '@/api/client';
import { unregisterPush } from '@/notifications/push';
import { sessionStorage } from './storage';

interface AuthState {
  user: AuthUser | null;
  /** API oturum anahtarı; anlık bildirim bağlantısı için. */
  token: string | null;
  isLoading: boolean;
  login: (email: string, password: string, role: Role) => Promise<void>;
  registerCustomer: (body: RegisterCustomerRequest) => Promise<void>;
  registerBusiness: (body: RegisterBusinessRequest) => Promise<void>;
  /** Davet koduyla çalışan hesabı açar ve giriş yapar. */
  activateEmployee: (code: string, email: string, password: string) => Promise<void>;
  /** Google id_token / Facebook access_token ile giriş. */
  externalLogin: (provider: ExternalProvider, token: string, role: Role) => Promise<void>;
  /** E-postadaki kodla yeni şifre belirler ve oturum açar. */
  resetPassword: (email: string, role: Role, code: string, newPassword: string) => Promise<void>;
  logout: () => Promise<void>;
  /** İşletme ↔ müşteri modu arasında geçer. */
  switchRole: () => Promise<void>;
  /** Aynı e-postalı ayrı müşteri hesabını işletmeye bağlar ve müşteri moduna geçer. */
  linkCustomer: (password: string) => Promise<void>;
  /** Profil adı değiştiğinde başlıklarda güncel görünmesi için. */
  updateUserName: (name: string) => void;
}

const AuthContext = createContext<AuthState | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const persist = useCallback(async (next: AuthResponse | null) => {
    setAuthToken(next?.token ?? null);
    setSession(next);
    if (next) await sessionStorage.set(JSON.stringify(next));
    else await sessionStorage.clear();
  }, []);

  useEffect(() => {
    (async () => {
      try {
        const raw = await sessionStorage.get();
        if (raw) {
          const saved = JSON.parse(raw) as AuthResponse;
          if (new Date(saved.expiresAt).getTime() > Date.now()) {
            setAuthToken(saved.token);
            setSession(saved);
          } else {
            await sessionStorage.clear();
          }
        }
      } catch {
        await sessionStorage.clear();
      } finally {
        setIsLoading(false);
      }
    })();
  }, []);

  useEffect(() => {
    setUnauthorizedHandler(() => void persist(null));
    return () => setUnauthorizedHandler(null);
  }, [persist]);

  const value = useMemo<AuthState>(
    () => ({
      user: session?.user ?? null,
      token: session?.token ?? null,
      isLoading,
      login: async (email, password, role) => persist(await api.auth.login(email.trim(), password, role)),
      registerCustomer: async (body) => persist(await api.auth.registerCustomer(body)),
      registerBusiness: async (body) => persist(await api.auth.registerBusiness(body)),
      activateEmployee: async (code, email, password) => persist(await api.auth.activateEmployee(code, email, password)),
      externalLogin: async (provider, token, role) => persist(await api.auth.externalLogin(provider, token, role)),
      resetPassword: async (email, role, code, newPassword) =>
        persist(await api.auth.resetPassword(email.trim(), role, code.trim(), newPassword)),
      logout: async () => {
        await unregisterPush();
        await persist(null);
      },
      switchRole: async () => persist(await api.auth.switchRole()),
      linkCustomer: async (password) => persist(await api.auth.linkCustomer(password)),
      updateUserName: (name) => {
        if (!session) return;
        void persist({ ...session, user: { ...session.user, name } });
      },
    }),
    [session, isLoading, persist],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth, AuthProvider içinde kullanılmalı.');
  return ctx;
}
