import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

import { api, type AuthResponse, type ExternalProvider, type AuthUser, type OpenBusinessRequest, type RegisterBusinessRequest, type RegisterCustomerRequest, type Role } from '@/api';
import { setAuthToken, setUnauthorizedHandler } from '@/api/client';
import { unregisterPush } from '@/notifications/push';
import { sessionStorage } from './storage';

interface AuthState {
  user: AuthUser | null;
  /** API oturum anahtarı; anlık bildirim bağlantısı için. */
  token: string | null;
  isLoading: boolean;
  /** Tek giriş: açılacak modu (işletme, çalışan, müşteri) API belirler. */
  login: (email: string, password: string) => Promise<void>;
  registerCustomer: (body: RegisterCustomerRequest) => Promise<void>;
  registerBusiness: (body: RegisterBusinessRequest) => Promise<void>;
  /** Google id_token / Facebook access_token ile giriş. */
  externalLogin: (provider: ExternalProvider, token: string) => Promise<void>;
  /** E-postadaki kodla yeni şifre belirler ve oturum açar. */
  resetPassword: (email: string, code: string, newPassword: string) => Promise<void>;
  logout: () => Promise<void>;
  /** Hesabın başka bir moduna geçer (müşteri, işletmesi, çalıştığı bir işletme). */
  switchMode: (role: Role, id?: number) => Promise<void>;
  /** Hesaba işletme açar ve işletme moduna geçer. */
  openBusiness: (body: OpenBusinessRequest) => Promise<void>;
  /** Ekip davetini kabul eder ve çalışan moduna geçer. */
  acceptInvite: (id: number) => Promise<void>;
  /** İşletmeden ayrılır; hesabın kalan modlarından birine geçer. */
  leaveBusiness: () => Promise<void>;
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
          // Tek hesaba geçişten önce kaydedilmiş oturumlarda mod listesi yoktur; yeniden giriş gerekir.
          if (new Date(saved.expiresAt).getTime() > Date.now() && Array.isArray(saved.user?.modes)) {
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
      login: async (email, password) => persist(await api.auth.login(email.trim(), password)),
      registerCustomer: async (body) => persist(await api.auth.registerCustomer(body)),
      registerBusiness: async (body) => persist(await api.auth.registerBusiness(body)),
      externalLogin: async (provider, token) => persist(await api.auth.externalLogin(provider, token)),
      resetPassword: async (email, code, newPassword) => persist(await api.auth.resetPassword(email.trim(), code.trim(), newPassword)),
      logout: async () => {
        await unregisterPush();
        await persist(null);
      },
      switchMode: async (role, id) => persist(await api.auth.switchMode(role, id)),
      openBusiness: async (body) => persist(await api.auth.openBusiness(body)),
      acceptInvite: async (id) => persist(await api.account.acceptInvite(id)),
      leaveBusiness: async () => {
        if (!session) return;
        // Ayrılınca çalışan modunun token'ı geçersizleşir; önce kalacak modun token'ı alınır.
        const next = session.user.modes.find((m) => m.role !== 'Employee' || m.id !== session.user.id)!;
        const target = await api.auth.switchMode(next.role, next.id);
        await api.employee.leave();
        setAuthToken(target.token);
        await persist(await api.auth.me());
      },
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
