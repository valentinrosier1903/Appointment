import { router } from 'expo-router';
import { useState } from 'react';

import { api, type Appointment } from '@/api';
import { AppointmentCard } from '@/components/appointment-card';
import { AppText, Button, Hero, confirm, EmptyState, ErrorBanner, LoadingView, notify, Screen, Segmented } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage, useApi } from '@/hooks/use-api';
import { isUpcoming } from '@/utils/format';

export default function MyAppointmentsScreen() {
  const [tab, setTab] = useState<'upcoming' | 'past'>('upcoming');
  const [busyId, setBusyId] = useState<number | null>(null);
  const { data, loading, error, refreshing, refresh, setData } = useApi(() => api.appointments.mine());

  const upcoming = (data ?? []).filter(isUpcoming).sort((a, b) => (a.appointmentDate + a.startHour).localeCompare(b.appointmentDate + b.startHour));
  const past = (data ?? []).filter((a) => !isUpcoming(a));
  const list = tab === 'upcoming' ? upcoming : past;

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

  return (
    <Screen
      refreshing={refreshing}
      onRefresh={refresh}
      hero={<Hero title="Randevularım" subtitle={upcoming.length ? `${upcoming.length} yaklaşan randevunuz var` : 'Yaklaşan randevunuz yok'} />}>
      <Segmented
        value={tab}
        onChange={setTab}
        options={[
          { value: 'upcoming', label: `Yaklaşan (${upcoming.length})` },
          { value: 'past', label: 'Geçmiş' },
        ]}
      />
      <AppText style={{ height: Spacing.lg }}>{''}</AppText>

      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : list.length === 0 ? (
        <EmptyState
          icon="calendar-clear-outline"
          title={tab === 'upcoming' ? 'Yaklaşan randevunuz yok' : 'Geçmiş randevu yok'}
          message={tab === 'upcoming' ? 'Keşfet sekmesinden bir işletme seçerek randevu alabilirsiniz.' : undefined}
          action={tab === 'upcoming' ? <Button title="İşletmeleri keşfet" icon="compass-outline" onPress={() => router.navigate('/(customer)/(tabs)')} /> : undefined}
        />
      ) : (
        list.map((a) => (
          <AppointmentCard
            key={a.no}
            appointment={a}
            perspective="customer"
            actions={
              tab === 'upcoming' ? (
                <>
                  <Button size="sm" variant="secondary" title="İşletme" onPress={() => router.push({ pathname: '/business/[id]', params: { id: a.businessId } })} />
                  <Button size="sm" variant="danger" title="İptal et" loading={busyId === a.no} onPress={() => cancel(a)} />
                </>
              ) : (
                <Button size="sm" variant="secondary" icon="refresh" title="Tekrar al" onPress={() => router.push({ pathname: '/book', params: { businessId: a.businessId, serviceId: a.businessServiceId } })} />
              )
            }
          />
        ))
      )}
    </Screen>
  );
}
