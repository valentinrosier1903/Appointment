import { Ionicons } from '@expo/vector-icons';
import { router, useLocalSearchParams } from 'expo-router';
import { useCallback, useEffect, useMemo, useState } from 'react';
import { Pressable, Text, View } from 'react-native';

import { api, type AvailableSlot, type BusinessDetail } from '@/api';
import { DateStrip } from '@/components/date-strip';
import { AppText, Button, Card, Chip, ChipScroller, EmptyState, ErrorBanner, LoadingView, notify, Row, Screen, SectionHeader, TextField } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { formatDateLong, formatDuration, formatPrice, formatTime, today } from '@/utils/format';

export default function BookScreen() {
  const c = useTheme();
  const params = useLocalSearchParams<{ businessId: string; serviceId?: string }>();
  const businessId = Number(params.businessId);

  const [business, setBusiness] = useState<BusinessDetail | null>(null);
  const [serviceId, setServiceId] = useState<number | undefined>(params.serviceId ? Number(params.serviceId) : undefined);
  const [selectedEmployeeId, setEmployeeId] = useState<number | undefined>();
  const [date, setDate] = useState(today());
  const [slotsState, setSlotsState] = useState<{ key: string; slots: AvailableSlot[] } | null>(null);
  const [selectedSlot, setSlot] = useState<{ key: string; start: string } | null>(null);
  const [notes, setNotes] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.businesses
      .get(businessId)
      .then((b) => {
        setBusiness(b);
        setServiceId((current) => current ?? b.services[0]?.no);
      })
      .catch((e) => setError(errorMessage(e)));
  }, [businessId]);

  const service = business?.services.find((s) => s.no === serviceId);
  const employees = useMemo(
    () => business?.employees.filter((e) => e.serviceIds.length === 0 || (serviceId && e.serviceIds.includes(serviceId))) ?? [],
    [business, serviceId],
  );

  // Seçilen çalışan bu hizmeti vermiyorsa "fark etmez" kabul edilir.
  const employeeId = employees.some((e) => e.no === selectedEmployeeId) ? selectedEmployeeId : undefined;

  // Hizmet/çalışan/tarih değişince saat listesi ve seçili saat geçersiz olur.
  const slotKey = `${serviceId}|${employeeId}|${date}`;
  const slots = slotsState?.key === slotKey ? slotsState.slots : null;
  const slot = selectedSlot?.key === slotKey ? selectedSlot.start : undefined;

  const loadSlots = useCallback(() => {
    if (!serviceId) return () => undefined;
    let cancelled = false;
    const key = `${serviceId}|${employeeId}|${date}`;
    api.businesses
      .slots(businessId, serviceId, date, employeeId)
      .then((s) => !cancelled && setSlotsState({ key, slots: s }))
      .catch((e) => {
        if (!cancelled) {
          setSlotsState({ key, slots: [] });
          setError(errorMessage(e));
        }
      });
    return () => {
      cancelled = true;
    };
  }, [businessId, serviceId, date, employeeId]);

  useEffect(loadSlots, [loadSlots]);

  async function submit() {
    if (!serviceId || !slot) return;
    setSaving(true);
    setError(null);
    try {
      await api.appointments.create({
        businessId,
        businessServiceId: serviceId,
        employeeId,
        appointmentDate: date,
        startHour: slot,
        notes: notes.trim() || undefined,
      });
      notify('Randevunuz alındı 🎉', 'İşletme onayladığında randevularım ekranında görebilirsiniz.');
      router.dismissTo('/(customer)/(tabs)/appointments');
    } catch (e) {
      setError(errorMessage(e));
      setSlot(null);
      loadSlots(); // Saat dolmuş olabilir; listeyi yenile
    } finally {
      setSaving(false);
    }
  }

  if (!business) return error ? <Screen edges={[]}><ErrorBanner message={error} /></Screen> : <LoadingView />;

  return (
    <Screen
      edges={[]}
      footer={
        <Row style={{ justifyContent: 'space-between' }}>
          <View style={{ flex: 1 }}>
            <AppText variant="caption">{slot ? `${formatDateLong(date)} · ${formatTime(slot)}` : 'Saat seçiniz'}</AppText>
            <AppText variant="heading">{service ? formatPrice(service.price) : '-'}</AppText>
          </View>
          <Button title="Onayla" icon="checkmark" onPress={submit} loading={saving} disabled={!slot} style={{ minWidth: 140 }} />
        </Row>
      }>
      <AppText variant="heading">{business.name}</AppText>
      {error ? <View style={{ marginTop: Spacing.md }}><ErrorBanner message={error} /></View> : null}

      <SectionHeader title="1 · Hizmet" />
      <ChipScroller>
        {business.services.map((s) => (
          <Chip key={s.no} label={`${s.name} · ${formatDuration(s.duration)}`} selected={s.no === serviceId} onPress={() => setServiceId(s.no)} />
        ))}
      </ChipScroller>

      {business.employees.length > 0 ? (
        <>
          <SectionHeader title="2 · Çalışan" />
          <ChipScroller>
            <Chip label="Fark etmez" selected={!employeeId} onPress={() => setEmployeeId(undefined)} />
            {employees.map((e) => (
              <Chip key={e.no} label={e.fullName} selected={e.no === employeeId} onPress={() => setEmployeeId(e.no)} />
            ))}
          </ChipScroller>
        </>
      ) : null}

      <SectionHeader title={`${business.employees.length > 0 ? 3 : 2} · Tarih`} />
      <DateStrip value={date} onChange={setDate} />

      <SectionHeader title={`${business.employees.length > 0 ? 4 : 3} · Saat`} />
      {slots === null ? (
        <LoadingView />
      ) : slots.length === 0 ? (
        <Card>
          <EmptyState icon="moon-outline" title="Müsait saat yok" message="Bu gün için boş saat kalmadı ya da işletme kapalı. Başka bir gün seçin." />
        </Card>
      ) : (
        <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: Spacing.sm }}>
          {slots.map((s) => {
            const selected = s.startHour === slot;
            return (
              <Pressable
                key={s.startHour}
                onPress={() => setSlot({ key: slotKey, start: s.startHour })}
                style={{
                  width: '23%',
                  minWidth: 70,
                  paddingVertical: 12,
                  borderRadius: Radius.md,
                  borderWidth: 1,
                  alignItems: 'center',
                  backgroundColor: selected ? c.primary : c.card,
                  borderColor: selected ? c.primary : c.border,
                }}>
                <Text style={{ color: selected ? c.onPrimary : c.text, fontWeight: '700' }}>{formatTime(s.startHour)}</Text>
              </Pressable>
            );
          })}
        </View>
      )}

      <SectionHeader title="Not (isteğe bağlı)" />
      <TextField value={notes} onChangeText={setNotes} placeholder="İşletmeye iletmek istediğiniz not" multiline style={{ minHeight: 60 }} />

      {service ? (
        <Row gap={6} style={{ marginBottom: Spacing.lg }}>
          <Ionicons name="information-circle-outline" size={16} color={c.textSecondary} />
          <AppText variant="caption" style={{ flex: 1 }}>
            Randevunuz işletme onayına gönderilir. Randevu saatinden önce iptal edebilirsiniz.
          </AppText>
        </Row>
      ) : null}
    </Screen>
  );
}
