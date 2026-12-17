import { router } from 'expo-router';
import { Linking, Platform } from 'react-native';

import type { Appointment, BusinessDetail } from '@/api';

/** Geçmiş yoksa (ör. bağlantıyla açıldıysa) ana sayfaya döner. */
export function goBack() {
  if (router.canGoBack()) router.back();
  else router.replace('/');
}

export const addressOf = (b: BusinessDetail) => [b.info.address, b.info.region, b.info.city].filter(Boolean).join(', ');

/** Konum varsa koordinat, yoksa açık adres; ikisi de yoksa null. */
export function directionsTarget(b: BusinessDetail): string | null {
  if (b.info.latitude != null && b.info.longitude != null) return `${b.info.latitude},${b.info.longitude}`;
  return b.info.address ? addressOf(b) : null;
}

export function openDirections(target: string) {
  const q = encodeURIComponent(target);
  return Linking.openURL(
    Platform.select({ ios: `http://maps.apple.com/?daddr=${q}`, default: `https://www.google.com/maps/dir/?api=1&destination=${q}` }),
  );
}

/** Randevuyu Google Takvim'in "etkinlik oluştur" ekranında açar; kaydı kullanıcı onaylar. */
export function openInCalendar(a: Appointment) {
  const stamp = (time: string) => `${a.appointmentDate.replace(/-/g, '')}T${time.slice(0, 5).replace(':', '')}00`;
  const query = new URLSearchParams({
    action: 'TEMPLATE',
    text: `${a.serviceName} · ${a.businessName}`,
    dates: `${stamp(a.startHour)}/${stamp(a.endHour)}`,
  });
  return Linking.openURL(`https://calendar.google.com/calendar/render?${query.toString()}`);
}
