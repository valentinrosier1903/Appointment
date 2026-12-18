import type { Href } from 'expo-router';

import type { NotificationTarget } from './push';

/** Bildirime dokununca açılacak ekran; ayrı bir ekranı yoksa null (bildirimler listesi yeterli). */
export function screenFor(n: NotificationTarget): Href | null {
  // `at`: aynı ekran açıkken gelen yeni dokunuş da sekmeyi değiştirebilsin.
  const at = String(Date.now());
  if (n.type === 'EmployeeInvite') return '/invites';
  if (n.role === 'Business') return n.type === 'AppointmentRequested' ? { pathname: '/(business)/(tabs)', params: { view: 'pending', at } } : null;
  if (n.role === 'Employee') return n.type === 'AppointmentRequested' ? { pathname: '/(employee)/(tabs)', params: { view: 'pending', at } } : null;
  if (n.type === 'AppointmentApproved') return { pathname: '/(customer)/(tabs)/appointments', params: { tab: 'upcoming', at } };
  if (n.type === 'AppointmentCancelled') return { pathname: '/(customer)/(tabs)/appointments', params: { tab: 'past', at } };
  if (n.type === 'Announcement' && n.businessId) return { pathname: '/business/[id]', params: { id: n.businessId } };
  return null;
}
