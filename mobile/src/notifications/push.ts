import Constants, { ExecutionEnvironment } from 'expo-constants';
import { Platform } from 'react-native';

import { api, type AppNotification, type Role } from '@/api';

/** Bildirimin push ile gelen özeti (API: NotificationDispatcher). */
export type NotificationTarget = Pick<AppNotification, 'type' | 'appointmentId' | 'businessId'> & { no?: number; role: Role; userId?: number };

/**
 * ready: uygulama kapalıyken de bildirim gelir. denied: kullanıcı izin vermedi.
 * unavailable: bu sürümde push yok (web, Android'de Expo Go, EAS projesi tanımsız).
 */
export type PushStatus = 'unknown' | 'ready' | 'denied' | 'unavailable';

/** API'deki ExpoPushSender.AndroidChannel ile aynı olmalı. */
const ANDROID_CHANNEL = 'randevu';

const isExpoGo = Constants.executionEnvironment === ExecutionEnvironment.StoreClient;
// Android'de Expo Go push içermez; kütüphaneyi yüklemek bile hata verir.
const supported = Platform.OS === 'ios' || (Platform.OS === 'android' && !isExpoGo);
const projectId: string | undefined = Constants.expoConfig?.extra?.eas?.projectId ?? Constants.easConfig?.projectId;

let registeredToken: string | null = null;

/** İzin ister, telefonu hesaba bağlar. */
export async function registerPush(): Promise<PushStatus> {
  if (!supported) return 'unavailable';
  const Notifications = await import('expo-notifications');
  if (Platform.OS === 'android') {
    // Android 13+ izin penceresi ancak kanal varken açılır.
    await Notifications.setNotificationChannelAsync(ANDROID_CHANNEL, {
      name: 'Randevu bildirimleri',
      importance: Notifications.AndroidImportance.MAX,
      vibrationPattern: [0, 250, 250, 250],
    });
  }
  let permission = await Notifications.getPermissionsAsync();
  if (!permission.granted && permission.canAskAgain) permission = await Notifications.requestPermissionsAsync();
  if (!permission.granted) return 'denied';
  if (!projectId) return 'unavailable';

  const { data: token } = await Notifications.getExpoPushTokenAsync({ projectId });
  await api.notifications.registerDevice(token, Platform.OS);
  registeredToken = token;
  return 'ready';
}

/** Çıkışta çağrılır; telefona bu hesabın bildirimleri gelmeye devam etmesin. Ağ yoksa çıkışı bekletmez. */
export async function unregisterPush(): Promise<void> {
  const token = registeredToken;
  if (!token) return;
  registeredToken = null;
  await Promise.race([api.notifications.removeDevice(token).catch(() => undefined), new Promise((resolve) => setTimeout(resolve, 3000))]);
}

/** Telefon bildirimlerini dinler. `inAppActive`: uygulama içi bildirim gösteriliyorsa telefon ayrıca göstermesin. */
export function listenPush(inAppActive: () => boolean, onOpen: (target: NotificationTarget) => void): () => void {
  if (!supported) return () => undefined;
  let stopped = false;
  let remove: (() => void) | undefined;
  void import('expo-notifications').then((Notifications) => {
    if (stopped) return;
    Notifications.setNotificationHandler({
      handleNotification: async () => {
        const show = !inAppActive();
        return { shouldShowBanner: show, shouldShowList: show, shouldPlaySound: show, shouldSetBadge: false };
      },
    });
    const open = (data: Record<string, unknown> | undefined) => {
      Notifications.clearLastNotificationResponse();
      if (data?.role && data.type) onOpen(data as unknown as NotificationTarget);
    };
    // Uygulama bildirime dokunularak açıldıysa olay dinleyiciden önce gerçekleşmiştir.
    const last = Notifications.getLastNotificationResponse();
    if (last) open(last.notification.request.content.data);
    const subscription = Notifications.addNotificationResponseReceivedListener((r) => open(r.notification.request.content.data));
    remove = () => subscription.remove();
  });
  return () => {
    stopped = true;
    remove?.();
  };
}
