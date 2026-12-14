import { useState } from 'react';
import { View } from 'react-native';

import { api, type Appointment } from '@/api';
import { AppointmentCard } from '@/components/appointment-card';
import { DateStrip } from '@/components/date-strip';
import { AppText, Button, Card, confirm, EmptyState, ErrorBanner, LoadingView, notify, Row, Screen, Segmented } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage, useApi } from '@/hooks/use-api';
import { useAuth } from '@/auth/auth-context';
import { useTheme } from '@/hooks/use-theme';
import { formatPrice, relativeDayLabel, today } from '@/utils/format';

type Action = 'approve' | 'cancel' | 'complete';

export default function BusinessAppointmentsScreen() {
  const c = useTheme();
  const { user } = useAuth();
  const [view, setView] = useState<'day' | 'pending'>('day');
  const [date, setDate] = useState(today());
  const [busy, setBusy] = useState<string | null>(null);

  const day = useApi(() => api.myBusiness.appointments({ from: date, to: date }), [date]);
  const pending = useApi(() => api.myBusiness.appointments({ from: today(), status: 'Pending' }));
  const current = view === 'day' ? day : pending;

  const active = (day.data ?? []).filter((a) => a.status !== 'Cancelled');
  const revenue = active.reduce((sum, a) => sum + a.price, 0);

  async function act(a: Appointment, action: Action) {
    if (action === 'cancel' && !(await confirm('Randevuyu iptal et', `${a.customerName} adlı müşterinin randevusu iptal edilsin mi?`, 'İptal et', true))) return;
    setBusy(`${a.no}-${action}`);
    try {
      const fn = { approve: api.myBusiness.approve, cancel: api.myBusiness.cancel, complete: api.myBusiness.complete }[action];
      await fn(a.no);
      await Promise.all([day.reload(), pending.reload()]);
    } catch (e) {
      notify('İşlem başarısız', errorMessage(e));
    } finally {
      setBusy(null);
    }
  }

  function actions(a: Appointment) {
    const isBusy = (x: Action) => busy === `${a.no}-${x}`;
    if (a.status === 'Pending')
      return (
        <>
          <Button size="sm" variant="danger" title="Reddet" loading={isBusy('cancel')} onPress={() => act(a, 'cancel')} />
          <Button size="sm" variant="success" icon="checkmark" title="Onayla" loading={isBusy('approve')} onPress={() => act(a, 'approve')} />
        </>
      );
    if (a.status === 'Approved')
      return (
        <>
          <Button size="sm" variant="danger" title="İptal" loading={isBusy('cancel')} onPress={() => act(a, 'cancel')} />
          <Button size="sm" variant="secondary" icon="checkmark-done" title="Tamamlandı" loading={isBusy('complete')} onPress={() => act(a, 'complete')} />
        </>
      );
    return undefined;
  }

  const list = current.data ?? [];

  return (
    <Screen refreshing={current.refreshing} onRefresh={current.refresh}>
      <AppText variant="caption">{user?.name}</AppText>
      <AppText variant="title" style={{ marginBottom: Spacing.lg }}>
        Randevular
      </AppText>

      <Segmented
        value={view}
        onChange={setView}
        options={[
          { value: 'day', label: 'Takvim' },
          { value: 'pending', label: `Onay bekleyen${pending.data?.length ? ` (${pending.data.length})` : ''}` },
        ]}
      />
      <View style={{ height: Spacing.lg }} />

      {view === 'day' ? (
        <>
          <DateStrip value={date} onChange={setDate} startOffset={-7} days={45} />
          <Row style={{ marginVertical: Spacing.lg }} gap={Spacing.md}>
            <Card style={{ flex: 1, padding: Spacing.md }}>
              <AppText variant="caption">{relativeDayLabel(date)}</AppText>
              <AppText variant="heading">{active.length} randevu</AppText>
            </Card>
            <Card style={{ flex: 1, padding: Spacing.md }}>
              <AppText variant="caption">Tahmini ciro</AppText>
              <AppText variant="heading" color={c.success}>
                {formatPrice(revenue)}
              </AppText>
            </Card>
          </Row>
        </>
      ) : null}

      {current.error ? <ErrorBanner message={current.error} onRetry={current.refresh} /> : null}
      {current.loading ? (
        <LoadingView />
      ) : list.length === 0 ? (
        <EmptyState
          icon={view === 'day' ? 'calendar-clear-outline' : 'checkmark-done-circle-outline'}
          title={view === 'day' ? 'Bu gün için randevu yok' : 'Onay bekleyen randevu yok'}
          message={view === 'day' ? 'Müşterileriniz randevu aldıkça burada görünecek.' : 'Tüm talepler yanıtlandı.'}
        />
      ) : (
        list.map((a) => <AppointmentCard key={a.no} appointment={a} perspective="business" showDate={view === 'pending'} actions={actions(a)} />)
      )}
    </Screen>
  );
}
