import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Linking, StyleSheet, View } from 'react-native';

import { api, type Appointment } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { NotificationBell } from '@/components/notification-bell';
import { RoleSwitchButton } from '@/components/preferences';
import {
  AppText,
  confirm,
  EmptyState,
  ErrorBanner,
  LoadingView,
  notify,
  Screen,
  Section,
  Segmented,
  StatTile,
  TimelineGap,
  TimelineItem,
  WeekPicker,
} from '@/components/ui';
import { errorMessage, useApi } from '@/hooks/use-api';
import { useLiveReload } from '@/notifications';
import { spacing, useTheme } from '@/theme';
import { formatDateTitle, formatPrice, formatTime, isUpcoming, sortByStart, today } from '@/utils/format';

type Action = 'approve' | 'cancel' | 'complete';

export default function BusinessAppointmentsScreen() {
  const { colors } = useTheme();
  const { user } = useAuth();
  const [view, setView] = useState<'day' | 'pending'>('day');
  const [date, setDate] = useState(today());
  // Bildirime dokunularak gelindiyse istenen sekme açılır.
  const params = useLocalSearchParams<{ view?: string; at?: string }>();
  const [openedAt, setOpenedAt] = useState<string>();
  if (params.at && params.at !== openedAt) {
    setOpenedAt(params.at);
    if (params.view === 'pending') setView('pending');
  }
  const [busyId, setBusyId] = useState<number | null>(null);

  const day = useApi(() => api.myBusiness.appointments({ from: date, to: date }), [date]);
  const pending = useApi(() => api.myBusiness.appointments({ from: today(), status: 'Pending' }));
  const current = view === 'day' ? day : pending;
  useLiveReload(() => Promise.all([day.reload(), pending.reload()]));

  const active = (day.data ?? []).filter((a) => a.status !== 'Cancelled');
  const revenue = active.reduce((sum, a) => sum + a.price, 0);

  async function act(a: Appointment, action: Action) {
    if (action === 'cancel' && !(await confirm('Randevuyu iptal et', `${a.customerName} adlı müşterinin randevusu iptal edilsin mi?`, 'İptal et', true))) return;
    setBusyId(a.no);
    try {
      const fn = { approve: api.myBusiness.approve, cancel: api.myBusiness.cancel, complete: api.myBusiness.complete }[action];
      await fn(a.no);
      await Promise.all([day.reload(), pending.reload()]);
    } catch (e) {
      notify('İşlem başarısız', errorMessage(e));
    } finally {
      setBusyId(null);
    }
  }

  // Ret ayrı bir API işlemi değil; bekleyen randevu da iptal edilir.
  function item(a: Appointment) {
    const pendingOne = a.status === 'Pending';
    const open = pendingOne || a.status === 'Approved';
    const phone = a.customerMobileNo?.replace(/\s/g, '');
    let accept;
    if (pendingOne) accept = { title: 'Onayla', onPress: () => void act(a, 'approve') };
    // Randevu saati gelmeden tamamlandı yapılamaz (API de reddeder).
    else if (open && !isUpcoming(a)) accept = { title: 'Tamamla', onPress: () => void act(a, 'complete') };
    return (
      <TimelineItem
        key={a.no}
        start={formatTime(a.startHour)}
        end={formatTime(a.endHour)}
        title={`${a.customerName} · ${a.serviceName}`}
        detail={[a.employeeName, formatPrice(a.price)].filter(Boolean).join(' · ')}
        note={a.notes}
        status={a.status}
        busy={busyId === a.no}
        onCall={open && phone ? () => void Linking.openURL(`tel:${phone}`) : undefined}
        decline={open ? { title: pendingOne ? 'Reddet' : 'İptal et', onPress: () => void act(a, 'cancel') } : undefined}
        accept={accept}
      />
    );
  }

  const list = sortByStart(current.data ?? []);
  const pendingDates = [...new Set(list.map((a) => a.appointmentDate))];
  const waiting = active.filter((a) => a.status === 'Pending').length;

  return (
    <Screen
      contentStyle={styles.content}
      refreshing={current.refreshing}
      onRefresh={() => {
        void day.refresh();
        void pending.refresh();
      }}>
      <View style={styles.header}>
        <View style={styles.fill}>
          <AppText variant="segment" color={colors.textMuted} numberOfLines={1}>
            {user?.name}
          </AppText>
          <AppText variant="dateTitle" accessibilityRole="header">
            {formatDateTitle(date)}
          </AppText>
        </View>
        <NotificationBell />
        <RoleSwitchButton />
      </View>

      <View style={styles.stats}>
        <StatTile label="Randevu" value={day.data ? String(active.length) : '–'} />
        <StatTile label="Bekleyen" value={day.data ? String(waiting) : '–'} tone={waiting > 0 ? 'warning' : 'default'} />
        <StatTile label="Tahmini ciro" value={day.data ? formatPrice(revenue) : '–'} tone="accent" />
      </View>

      <WeekPicker
        tone="business"
        value={date}
        onChange={(iso) => {
          setDate(iso);
          setView('day');
        }}
        weeksBefore={1}
        weeksAfter={5}
      />

      <Segmented
        value={view}
        onChange={setView}
        options={[
          { value: 'day', label: 'Takvim' },
          { value: 'pending', label: `Onay bekleyen${pending.data?.length ? ` · ${pending.data.length}` : ''}` },
        ]}
      />

      {current.error ? <ErrorBanner message={current.error} onRetry={current.refresh} /> : null}
      {current.loading ? (
        <LoadingView />
      ) : list.length === 0 ? (
        current.error ? null : (
          <EmptyState message={view === 'day' ? 'Bu gün için randevu yok. Müşterileriniz randevu aldıkça burada görünecek.' : 'Onay bekleyen randevu yok. Tüm talepler yanıtlandı.'} />
        )
      ) : view === 'day' ? (
        <View style={styles.timeline}>
          {withGaps(list).map((x) => (x.kind === 'gap' ? <TimelineGap key={`gap-${x.start}`} start={x.start} end={x.end} /> : item(x.appointment)))}
        </View>
      ) : (
        pendingDates.map((d) => (
          <Section key={d} title={formatDateTitle(d)}>
            {list.filter((a) => a.appointmentDate === d).map(item)}
          </Section>
        ))
      )}
    </Screen>
  );
}

type TimelineEntry = { kind: 'gap'; start: string; end: string } | { kind: 'item'; appointment: Appointment };

/** Hiçbir randevunun olmadığı aralıkları araya ekler. İptal edilenler zamanı doldurmaz; boşluğun içinde kalanlar ondan sonra listelenir. */
function withGaps(sorted: Appointment[]): TimelineEntry[] {
  const entries: TimelineEntry[] = [];
  let busyUntil: string | null = null;
  let gapAt = 0;
  for (const appointment of sorted) {
    const start = formatTime(appointment.startHour);
    const end = formatTime(appointment.endHour);
    if (appointment.status !== 'Cancelled') {
      if (busyUntil && start > busyUntil) {
        while (gapAt < entries.length && startsBefore(entries[gapAt], busyUntil)) gapAt++;
        entries.splice(gapAt, 0, { kind: 'gap', start: busyUntil, end: start });
      }
      if (!busyUntil || end > busyUntil) busyUntil = end;
      entries.push({ kind: 'item', appointment });
      gapAt = entries.length;
    } else {
      entries.push({ kind: 'item', appointment });
    }
  }
  return entries;
}

const startsBefore = (entry: TimelineEntry, time: string) => entry.kind === 'item' && formatTime(entry.appointment.startHour) < time;

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.lg },
  header: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  stats: { flexDirection: 'row', gap: spacing.xs },
  timeline: { gap: spacing.sm },
});
