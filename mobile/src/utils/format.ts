import type { AppointmentStatus, DayOfWeek } from '@/api';

const MONTHS = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'];
const DAYS_SHORT = ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'];
const DAYS_LONG = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
const DAY_INDEX: Record<DayOfWeek, number> = {
  Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3, Thursday: 4, Friday: 5, Saturday: 6,
};

/** Yerel tarihi "YYYY-MM-DD" yapar. */
export function toIsoDate(d: Date): string {
  const m = `${d.getMonth() + 1}`.padStart(2, '0');
  const day = `${d.getDate()}`.padStart(2, '0');
  return `${d.getFullYear()}-${m}-${day}`;
}

export function parseIsoDate(iso: string): Date {
  const [y, m, d] = iso.split('-').map(Number);
  return new Date(y, m - 1, d);
}

export function addDays(d: Date, days: number): Date {
  const copy = new Date(d);
  copy.setDate(copy.getDate() + days);
  return copy;
}

export const today = () => toIsoDate(new Date());

/** "09:30:00" → "09:30" */
export const formatTime = (t: string) => t.slice(0, 5);

/** "2026-12-14" → "14 Aralık Pazartesi" */
export function formatDateLong(iso: string): string {
  const d = parseIsoDate(iso);
  return `${d.getDate()} ${MONTHS[d.getMonth()]} ${DAYS_LONG[d.getDay()]}`;
}

/** "2026-12-14" → "14 Ara" */
export function formatDateShort(iso: string): string {
  const d = parseIsoDate(iso);
  return `${d.getDate()} ${MONTHS[d.getMonth()].slice(0, 3)}`;
}

export function relativeDayLabel(iso: string): string {
  const t = today();
  if (iso === t) return 'Bugün';
  if (iso === toIsoDate(addDays(new Date(), 1))) return 'Yarın';
  if (iso === toIsoDate(addDays(new Date(), -1))) return 'Dün';
  return formatDateLong(iso);
}

export const dayShort = (d: Date) => DAYS_SHORT[d.getDay()];
export const dayName = (day: DayOfWeek) => DAYS_LONG[DAY_INDEX[day]];

export function formatPrice(value: number): string {
  return `${value.toLocaleString('tr-TR', { minimumFractionDigits: 0, maximumFractionDigits: 2 })} ₺`;
}

export function formatDuration(minutes: number): string {
  if (minutes < 60) return `${minutes} dk`;
  const h = Math.floor(minutes / 60);
  const m = minutes % 60;
  return m ? `${h} sa ${m} dk` : `${h} sa`;
}

export const STATUS_LABEL: Record<AppointmentStatus, string> = {
  Pending: 'Onay bekliyor',
  Approved: 'Onaylandı',
  Cancelled: 'İptal edildi',
  Completed: 'Tamamlandı',
};

export function isUpcoming(a: { appointmentDate: string; startHour: string; status: AppointmentStatus }) {
  if (a.status !== 'Pending' && a.status !== 'Approved') return false;
  const [h, m] = a.startHour.split(':').map(Number);
  const d = parseIsoDate(a.appointmentDate);
  d.setHours(h, m);
  return d.getTime() > Date.now();
}
