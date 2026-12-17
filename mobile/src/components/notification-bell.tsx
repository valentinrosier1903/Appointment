import { router, useFocusEffect } from 'expo-router';
import { Bell } from 'lucide-react-native';
import { useCallback, useState } from 'react';

import { api } from '@/api';
import { IconButton } from './ui';

const POLL_MS = 30_000;

/** Başlıktaki zil: okunmamış bildirim varsa nokta gösterir, bildirimler ekranını açar. */
export function NotificationBell() {
  const [count, setCount] = useState(0);

  useFocusEffect(
    useCallback(() => {
      let alive = true;
      const load = () =>
        api.notifications
          .unreadCount()
          .then((n) => alive && setCount(n))
          .catch(() => undefined);
      void load();
      const timer = setInterval(load, POLL_MS);
      return () => {
        alive = false;
        clearInterval(timer);
      };
    }, []),
  );

  return <IconButton icon={Bell} dot={count > 0} label={count > 0 ? `Bildirimler, ${count} okunmamış` : 'Bildirimler'} onPress={() => router.push('/notifications')} />;
}
