import { router } from 'expo-router';
import { Bell } from 'lucide-react-native';

import { useNotifications } from '@/notifications';
import { IconButton } from './ui';

/** Başlıktaki zil: okunmamış bildirim varsa nokta gösterir, bildirimler ekranını açar. */
export function NotificationBell() {
  const { unread } = useNotifications();
  return <IconButton icon={Bell} dot={unread > 0} label={unread > 0 ? `Bildirimler, ${unread} okunmamış` : 'Bildirimler'} onPress={() => router.push('/notifications')} />;
}
