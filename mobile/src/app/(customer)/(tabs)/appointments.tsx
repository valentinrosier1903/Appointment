import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type Appointment } from '@/api';
import {
  AppointmentCard,
  AppText,
  Card,
  confirm,
  DateBox,
  EmptyState,
  ErrorBanner,
  LoadingView,
  notify,
  PastAppointmentCard,
  Screen,
  ScreenHeader,
  Section,
  Segmented,
  SoftButton,
} from '@/components/ui';
import { NotificationBell } from '@/components/notification-bell';
import { errorMessage, useApi } from '@/hooks/use-api';
import { useLiveReload } from '@/notifications';
import { spacing, useTheme } from '@/theme';
import { formatPrice, formatTime, isUpcoming, sortByStart } from '@/utils/format';
import { directionsTarget, openDirections, openInCalendar } from '@/utils/links';

const openBusiness = (a: Appointment) => router.push({ pathname: '/business/[id]', params: { id: a.businessId } });
const rebook = (a: Appointment) => router.push({ pathname: '/book', params: { businessId: a.businessId, serviceId: a.businessServiceId } });

export default function MyAppointmentsScreen() {
  const { colors } = useTheme();
  const [tab, setTab] = useState<'upcoming' | 'past'>('upcoming');
  const [busyId, setBusyId] = useState<number | null>(null);
  const { data, loading, error, refreshing, refresh, reload, setData } = useApi(() => api.appointments.mine());
  useLiveReload(reload);
  // Bildirime dokunularak gelindiyse istenen sekme açılır.
  const params = useLocalSearchParams<{ tab?: string; at?: string }>();
  const [openedAt, setOpenedAt] = useState<string>();
  if (params.at && params.at !== openedAt) {
    setOpenedAt(params.at);
    setTab(params.tab === 'past' ? 'past' : 'upcoming');
  }

  const upcoming = sortByStart((data ?? []).filter(isUpcoming));
  const past = sortByStart((data ?? []).filter((a) => !isUpcoming(a))).reverse();
  const list = tab === 'upcoming' ? upcoming : past;
  const lastVisit = past.find((a) => a.status === 'Completed');

  async function cancel(a: Appointment) {
    if (!(await confirm('Randevu iptali', `${a.businessName} randevunuzu iptal etmek istiyor musunuz?`, 'İptal et', true))) return;
    setBusyId(a.no);
    try {
      const updated = await api.appointments.cancel(a.no);
      setData((list) => list?.map((x) => (x.no === updated.no ? updated : x)));
    } catch (e) {
      notify('İptal edilemedi', errorMessage(e));
    } finally {
      setBusyId(null);
    }
  }

  // Randevu kaydında adres yok; dokununca işletme detayından alınır.
  async function directions(a: Appointment) {
    setBusyId(a.no);
    try {
      const target = directionsTarget(await api.businesses.get(a.businessId));
      if (target) await openDirections(target);
      else notify('Konum bulunamadı', 'İşletme henüz adres bilgisi eklememiş.');
    } catch (e) {
      notify('Yol tarifi açılamadı', errorMessage(e));
    } finally {
      setBusyId(null);
    }
  }

  return (
    <Screen contentStyle={styles.content} refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader title="Randevularım" subtitle={upcoming.length ? `${upcoming.length} yaklaşan randevunuz var` : 'Yaklaşan randevunuz yok'} right={<NotificationBell />} />
      <Segmented
        value={tab}
        onChange={setTab}
        options={[
          { value: 'upcoming', label: `Yaklaşan · ${upcoming.length}` },
          { value: 'past', label: 'Geçmiş' },
        ]}
      />

      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : list.length === 0 ? (
        error ? null : tab === 'upcoming' ? (
          <EmptyState message="Yaklaşan randevunuz yok" actionLabel="İşletmeleri keşfet" onAction={() => router.navigate('/(customer)/(tabs)')} />
        ) : (
          <EmptyState message="Geçmiş randevunuz yok" />
        )
      ) : tab === 'upcoming' ? (
        list.map((a) => (
          <AppointmentCard
            key={a.no}
            date={a.appointmentDate}
            timeRange={`${formatTime(a.startHour)} – ${formatTime(a.endHour)}`}
            businessName={a.businessName}
            detail={[a.serviceName, a.employeeName, formatPrice(a.price)].filter(Boolean).join(' · ')}
            status={a.status}
            busy={busyId === a.no}
            onPress={() => openBusiness(a)}
            onDirections={() => void directions(a)}
            onAddToCalendar={() => void openInCalendar(a)}
            onCancel={() => void cancel(a)}
          />
        ))
      ) : (
        list.map((a) => (
          <PastAppointmentCard key={a.no} date={a.appointmentDate} businessName={a.businessName} detail={a.serviceName} status={a.status} onRebook={() => rebook(a)} />
        ))
      )}

      {tab === 'upcoming' && lastVisit ? (
        <Section title="Tekrar randevu al">
          <Card style={styles.again}>
            <DateBox date={lastVisit.appointmentDate} muted />
            <View style={styles.fill}>
              <AppText variant="cardTitle" numberOfLines={1}>
                {lastVisit.businessName}
              </AppText>
              <AppText variant="caption" color={colors.textMuted} numberOfLines={1}>
                {lastVisit.serviceName}
              </AppText>
            </View>
            <SoftButton title="Aynısı" label={`${lastVisit.businessName}, ${lastVisit.serviceName}: aynısını al`} onPress={() => rebook(lastVisit)} />
          </Card>
        </Section>
      ) : null}
    </Screen>
  );
}

const styles = StyleSheet.create({
  content: { gap: spacing.md },
  fill: { flex: 1 },
  again: { flexDirection: 'row', alignItems: 'center', gap: 14 },
});
