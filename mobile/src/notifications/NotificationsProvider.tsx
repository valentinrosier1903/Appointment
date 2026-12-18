import { router, useFocusEffect, useSegments } from 'expo-router';
import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import { AppState } from 'react-native';

import { api, type AppNotification } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { NotificationBanner } from './NotificationBanner';
import { listenPush, registerPush, type NotificationTarget, type PushStatus } from './push';
import { connectRealtime } from './realtime';
import { screenFor } from './target';

/** Anlık bağlantı kurulamazsa okunmamış sayısı bu aralıkla yenilenir. */
const FALLBACK_POLL_MS = 30_000;

interface NotificationsState {
  unread: number;
  pushStatus: PushStatus;
  markAllRead: () => void;
  open: (n: NotificationTarget) => void;
  /** Yeni bildirimde ve bağlantı yeniden kurulduğunda çağrılır. */
  subscribe: (listener: () => void) => () => void;
}

const NotificationsContext = createContext<NotificationsState | null>(null);

export function NotificationsProvider({ children }: { children: ReactNode }) {
  const { user, token, switchRole } = useAuth();
  const [unread, setUnread] = useState(0);
  const [pushStatus, setPushStatus] = useState<PushStatus>('unknown');
  const [banner, setBanner] = useState<AppNotification | null>(null);
  const [pending, setPending] = useState<{ target: NotificationTarget; fromPush: boolean } | null>(null);
  const listeners = useRef(new Set<() => void>());
  const connection = useRef<ReturnType<typeof connectRealtime> | null>(null);
  const role = user?.role;

  const subscribe = useCallback((listener: () => void) => {
    listeners.current.add(listener);
    return () => {
      listeners.current.delete(listener);
    };
  }, []);

  // Oturum boyunca anlık bağlantı. Rol değişince token da değişir ve bağlantı yenilenir.
  useEffect(() => {
    if (!token || !role) return;
    let alive = true;
    const loadUnread = () =>
      api.notifications
        .unreadCount()
        .then((n) => alive && setUnread(n))
        .catch(() => undefined);
    const changed = () => {
      void loadUnread();
      listeners.current.forEach((l) => l());
    };
    const realtime = connectRealtime(token, {
      onConnected: changed,
      onNotification: (n) => {
        setBanner(n);
        changed();
      },
    });
    connection.current = realtime;
    void loadUnread();

    const poll = setInterval(() => {
      if (!realtime.isConnected()) changed();
    }, FALLBACK_POLL_MS);
    let wasInBackground = false;
    const appState = AppState.addEventListener('change', (state) => {
      if (state === 'background') wasInBackground = true;
      else if (state === 'active' && wasInBackground) {
        wasInBackground = false;
        realtime.reconnect();
      }
    });
    registerPush()
      .then((status) => alive && setPushStatus(status))
      .catch(() => alive && setPushStatus('unavailable'));

    return () => {
      alive = false;
      clearInterval(poll);
      appState.remove();
      realtime.close();
      connection.current = null;
      setUnread(0);
      setBanner(null);
    };
  }, [token, role]);

  const open = useCallback((target: NotificationTarget) => setPending({ target, fromPush: false }), []);

  useEffect(
    () =>
      listenPush(
        () => AppState.currentState === 'active' && !!connection.current?.isConnected(),
        (target) => setPending({ target, fromPush: true }),
      ),
    [],
  );

  // Uygulama bildirimle açıldığında önce oturumun ve ilk ekranın hazır olması beklenir.
  const ready = (useSegments() as string[]).length > 0 && !!role;
  useEffect(() => {
    if (!pending || !ready) return;
    const { target, fromPush } = pending;
    const go = async () => {
      setPending(null);
      setBanner(null);
      // Bildirim kişinin diğer profiline geldiyse (işletme ↔ müşteri modu) önce ona geçilir.
      if (target.role !== role) {
        // Çalışan hesabından ya da hesabına mod geçişi yoktur.
        if (target.role === 'Employee' || role === 'Employee') return;
        await switchRole();
        router.replace('/');
        return;
      }
      // Duyurunun tam metni listededir; telefondaki bildirim kısaltılmış olabilir.
      const screen = fromPush && target.type === 'Announcement' ? null : screenFor(target);
      router.navigate(screen ?? '/notifications');
    };
    void go().catch(() => undefined);
  }, [pending, ready, role, switchRole]);

  const markAllRead = useCallback(() => {
    api.notifications
      .readAll()
      .then(() => setUnread(0))
      .catch(() => undefined);
  }, []);

  const value = useMemo(() => ({ unread, pushStatus, markAllRead, open, subscribe }), [unread, pushStatus, markAllRead, open, subscribe]);
  const closeBanner = useCallback(() => setBanner(null), []);

  return (
    <NotificationsContext.Provider value={value}>
      {children}
      {banner ? (
        <NotificationBanner
          key={banner.no}
          notification={banner}
          onClose={closeBanner}
          onPress={() => setPending({ target: banner, fromPush: banner.type === 'Announcement' })}
        />
      ) : null}
    </NotificationsContext.Provider>
  );
}

export function useNotifications() {
  const ctx = useContext(NotificationsContext);
  if (!ctx) throw new Error('useNotifications, NotificationsProvider içinde kullanılmalı.');
  return ctx;
}

/** Ekran açıkken yeni bildirim geldiğinde verisini yeniler (ör. randevu listesi). */
export function useLiveReload(reload: () => unknown) {
  const { subscribe } = useNotifications();
  const latest = useRef(reload);
  useEffect(() => {
    latest.current = reload;
  });
  useFocusEffect(useCallback(() => subscribe(() => void latest.current()), [subscribe]));
}
