import type { DayOfWeek, WorkHour } from '@/api';
import { dayName, formatTime } from './format';

/** Pazartesiden başlayan hafta. */
export const WEEK: DayOfWeek[] = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
const SHORT: Record<DayOfWeek, string> = { Monday: 'Pzt', Tuesday: 'Sal', Wednesday: 'Çar', Thursday: 'Per', Friday: 'Cum', Saturday: 'Cmt', Sunday: 'Paz' };

export const dayOfWeek = (d: Date): DayOfWeek => WEEK[(d.getDay() + 6) % 7];

/** Çalışma saati tanımlıysa ve o gün kapalıysa true. Tanım yoksa karar sunucuya bırakılır. */
export function isClosedOn(hours: WorkHour[], d: Date): boolean {
  const day = hours.find((w) => w.dayOfWeek === dayOfWeek(d));
  return !!day && !day.isActive;
}

const ONES = ['a', 'e', 'ye', 'e', 'e', 'e', 'ya', 'ye', 'e', 'a'];
const TENS = ['', 'a', 'ye', 'a', 'a', 'ye'];

/** "18:00" → "18:00'e", "09:30" → "09:30'a" (okunuşa göre yönelme eki). */
export function timeDative(time: string): string {
  const [h, m] = time.split(':').map(Number);
  const last = m || h;
  const suffix = last % 10 === 0 && last > 0 ? TENS[last / 10] : ONES[last % 10];
  return `${time}'${suffix}`;
}

/** Açık/kapalı rozeti metni; çalışma saati hiç tanımlı değilse null. */
export function openStatus(hours: WorkHour[], now = new Date()): { open: boolean; label: string } | null {
  if (!hours.some((w) => w.isActive)) return null;
  const current = `${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
  for (let i = 0; i <= 7; i++) {
    const d = new Date(now);
    d.setDate(d.getDate() + i);
    const w = hours.find((x) => x.dayOfWeek === dayOfWeek(d));
    if (!w?.isActive) continue;
    const start = formatTime(w.startHour);
    const end = formatTime(w.endHour);
    if (i === 0) {
      if (current >= start && current < end) return { open: true, label: `Şu an açık · ${timeDative(end)} kadar` };
      if (current >= end) continue;
    }
    const when = i === 0 ? 'Bugün' : i === 1 ? 'Yarın' : dayName(w.dayOfWeek);
    return { open: false, label: `Kapalı · ${when} ${start}` };
  }
  return null;
}

/** "Pzt–Cmt 09:00–18:00 · Pazar kapalı" */
export function summarizeHours(hours: WorkHour[]): string {
  const groups: { days: DayOfWeek[]; text: string }[] = [];
  for (const day of WEEK) {
    const w = hours.find((x) => x.dayOfWeek === day);
    const text = w?.isActive ? `${formatTime(w.startHour)}–${formatTime(w.endHour)}` : 'kapalı';
    const last = groups[groups.length - 1];
    if (last?.text === text) last.days.push(day);
    else groups.push({ days: [day], text });
  }
  return groups
    .map(({ days, text }) => `${days.length === 1 ? dayName(days[0]) : `${SHORT[days[0]]}–${SHORT[days[days.length - 1]]}`} ${text}`)
    .join(' · ');
}
