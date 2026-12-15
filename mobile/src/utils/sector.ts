import type { IconName } from '@/components/ui';

/** Sektör adına göre ikon (API'deki hazır sektörlerle eşleşir, bilinmeyenler için genel ikon). */
export function sectorIcon(name?: string | null): IconName {
  const n = (name ?? '').toLocaleLowerCase('tr-TR');
  if (n.includes('kuaför') || n.includes('berber')) return 'cut-outline';
  if (n.includes('güzellik')) return 'sparkles-outline';
  if (n.includes('diş') || n.includes('klinik') || n.includes('sağlık')) return 'medkit-outline';
  if (n.includes('veteriner')) return 'paw-outline';
  if (n.includes('spor') || n.includes('fitness')) return 'barbell-outline';
  if (n.includes('danışman')) return 'chatbubbles-outline';
  return 'storefront-outline';
}

export function formatDistance(km?: number | null): string | null {
  if (km === undefined || km === null) return null;
  if (km < 1) return `${Math.max(50, Math.round((km * 1000) / 50) * 50)} m`;
  return `${km.toLocaleString('tr-TR', { maximumFractionDigits: km < 10 ? 1 : 0 })} km`;
}
