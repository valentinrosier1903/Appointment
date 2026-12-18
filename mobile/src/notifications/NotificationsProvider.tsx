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
  /** Hesaba gelmiş, yanıt bekleyen ekip daveti sayısı (her modda). */
  inviteCount: number;
  reloadInvites: () => void;
  markAllRead: () => void;
  open: (n: NotificationTarget) => void;
  /** Yeni bildirimde ve bağlantı yeniden kurulduğunda çağrılır. */
  subscribe: (listener: () => void) => () => void;
}

const NotificationsContext = createContext<NotificationsState | null>(null);

export function NotificationsProvider({ children }: { children: ReactNode }) {
  const { user, token, switchMode } = useAuth();
  const [unread, setUnread] = useState(0);
  const [pushStatus, setPushStatus] = useState<PushStatus>('unknown');
  const [banner, setBanner] = useState<AppNotification | null>(null);
  const [inviteCount, setInviteCount] = useState(0);
  // Aynı davet her mod geçişinde yeniden duyurulmasın.
  const announcedInvites = useRef(new Set<number>());
  const [pending, setPending] = useState<{ target: NotificationTarget; fromPush: boolean } | null>(null);
  const listeners = useRef(new Set<() => void>());
  const connection = useRef<ReturnType<typeof connectRealtime> | null>(null);
  const role = user?.role;
  const accountId = user?.accountId;

  /** Bekleyen davetleri yükler; `announce` ise yeni olanı ekranın üstünde gösterir (kişi hangi modda olursa olsun görsün). */
  const loadInvites = useCallback((announce: boolean) => {
    api.account
      .invites()
      .then((list) => {
        setInviteCount(list.length);
        const fresh = list.find((i) => !announcedInvites.current.has(i.id));
        list.forEach((i) => announcedInvites.current.add(i.id));
        if (announce && fresh && accountId)
          setBanner({
            no: -fresh.id,
            role: 'Customer',
            userId: accountId,
            type: 'EmployeeInvite',
            title: 'Ekip daveti',
            body: `${fresh.businessName} sizi ekibine davet ediyor. Yanıtlamak için dokunun.`,
            businessId: fresh.businessId,
            isRead: false,
            createdAt: new Date().toISOString(),
          });
      })
      .catch(() => undefined);
  }, [accountId]);
  const reloadInvites = useCallback(() => loadInvites(false), [loadInvites]);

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
        if (n.type === 'EmployeeInvite') {
          announcedInvites.current.clear();
          loadInvites(false);
        }
        changed();
      },
    });
    connection.current = realtime;
    void loadUnread();
    loadInvites(true);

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
      setInviteCount(0);
      setBanner(null);
    };
  }, [token, role, loadInvites]);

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
      // Davet hesaba gelir; hangi modda olunursa olunsun Davetler ekranı açılır.
      if (target.type === 'EmployeeInvite') {
        router.navigate('/invites');
        return;
      }
      // Bildirim hesabın başka bir moduna geldiyse (ör. müşteri modundayken işletmeye) önce o moda geçilir.
      if (target.role !== role || (target.userId != null && target.userId !== user?.id)) {
        const mode = user?.modes.find((m) => m.role === target.role && (target.userId == null || m.id === target.userId));
        if (!mode) return;
        await switchMode(mode.role, mode.id);
        router.replace('/');
        return;
      }
      // Duyurunun tam metni listededir; telefondaki bildirim kısaltılmış olabilir.
      const screen = fromPush && target.type === 'Announcement' ? null : screenFor(target);
      router.navigate(screen ?? '/notifications');
    };
    void go().catch(() => undefined);
  }, [pending, ready, role, user, switchMode]);

  const markAllRead = useCallback(() => {
    api.notifications
      .readAll()
      .then(() => setUnread(0))
      .catch(() => undefined);
  }, []);

  const value = useMemo(
    () => ({ unread, pushStatus, inviteCount, reloadInvites, markAllRead, open, subscribe }),
    [unread, pushStatus, inviteCount, reloadInvites, markAllRead, open, subscribe],
  );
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
