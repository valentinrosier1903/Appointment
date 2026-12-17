import { router, useLocalSearchParams } from 'expo-router';
import { Info } from 'lucide-react-native';
import { useCallback, useEffect, useMemo, useState } from 'react';
import { ScrollView, StyleSheet, View } from 'react-native';

import { api, type AvailableSlot, type BusinessDetail } from '@/api';
import {
  AppText,
  Avatar,
  BottomActionBar,
  Button,
  Card,
  Chip,
  ChipScroller,
  EmptyState,
  ErrorBanner,
  Icon,
  ListGroup,
  LoadingView,
  notify,
  Screen,
  ScreenHeader,
  Section,
  ServiceRow,
  Sheet,
  TextField,
  TextLink,
  TimeSlotGrid,
  WeekPicker,
} from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { addDays, formatDateMedium, formatDuration, formatPrice, formatTime, today, toIsoDate } from '@/utils/format';
import { goBack } from '@/utils/links';
import { isClosedOn } from '@/utils/work-hours';

export default function BookScreen() {
  const { colors } = useTheme();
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
  const [choosingService, setChoosingService] = useState(false);

  useEffect(() => {
    api.businesses
      .get(businessId)
      .then((b) => {
        setBusiness(b);
        setServiceId((current) => current ?? b.services[0]?.no);
        // Bugün kapalıysa ilk açık gün seçili gelir.
        const firstOpen = Array.from({ length: 7 }, (_, i) => addDays(new Date(), i)).find((d) => !isClosedOn(b.workHours, d));
        if (firstOpen) setDate(toIsoDate(firstOpen));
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
      notify('Randevu talebiniz gönderildi', 'İşletme onayladığında Randevularım ekranında görebilirsiniz.');
      router.dismissTo('/(customer)/(tabs)/appointments');
    } catch (e) {
      setError(errorMessage(e));
      setSlot(null);
      loadSlots(); // Saat dolmuş olabilir; listeyi yenile
    } finally {
      setSaving(false);
    }
  }

  if (!business) {
    return (
      <Screen>
        <ScreenHeader small title="Randevu al" onBack={goBack} />
        {error ? <ErrorBanner message={error} /> : <LoadingView />}
      </Screen>
    );
  }

  const noEmployee = business.employees.length > 0 && employees.length === 0;

  return (
    <Screen
      contentStyle={styles.content}
      footer={
        <BottomActionBar summary={slot ? `${formatDateMedium(date)} · ${formatTime(slot)}` : 'Saat seçin'} price={service ? formatPrice(service.price) : undefined}>
          <Button title="Onayla" onPress={submit} loading={saving} disabled={!slot} />
        </BottomActionBar>
      }>
      <View>
        <ScreenHeader small title="Randevu al" subtitle={business.name} onBack={goBack} />
        {error ? (
          <View style={styles.error}>
            <ErrorBanner message={error} />
          </View>
        ) : null}
        {service ? (
          <Card style={styles.service}>
            <View style={styles.fill}>
              <AppText variant="cardTitle">{service.name}</AppText>
              <AppText variant="caption" color={colors.textMuted}>
                {`${formatDuration(service.duration)} · ${formatPrice(service.price)}`}
              </AppText>
            </View>
            {business.services.length > 1 ? <TextLink title="Değiştir" accessibilityLabel="Hizmeti değiştir" onPress={() => setChoosingService(true)} /> : null}
          </Card>
        ) : business.services.length > 0 ? (
          <EmptyState message="Hizmet seçilmedi" actionLabel="Hizmet seç" onAction={() => setChoosingService(true)} />
        ) : (
          <EmptyState message="Bu işletme henüz hizmet eklemedi." />
        )}
      </View>

      {employees.length > 0 ? (
        <Section title="Kiminle?">
          <ChipScroller>
            <Chip soft label="Fark etmez" selected={!employeeId} onPress={() => setEmployeeId(undefined)} />
            {employees.map((e) => (
              <Chip
                key={e.no}
                soft
                label={e.fullName}
                selected={e.no === employeeId}
                onPress={() => setEmployeeId(e.no)}
                leading={<Avatar name={e.fullName} size={24} tone={e.no === employeeId ? 'accent' : 'soft'} />}
              />
            ))}
          </ChipScroller>
        </Section>
      ) : null}

      <WeekPicker title="Hangi gün?" value={date} onChange={setDate} weeksAfter={4} isClosed={(d) => isClosedOn(business.workHours, d)} />

      {!serviceId ? null : slots === null ? (
        <Section title="Saat">
          <LoadingView />
        </Section>
      ) : slots.length === 0 ? (
        <Section title="Saat">
          <EmptyState
            message={
              noEmployee
                ? 'İşletme bu hizmeti veren bir çalışan tanımlamamış. Başka bir hizmet seçebilirsiniz.'
                : 'Bu gün için boş saat yok. Başka bir gün seçin.'
            }
          />
        </Section>
      ) : (
        <TimeSlotGrid
          hint={date === today() ? 'Bugün için kalan saatler' : 'Müsait saatler'}
          slots={slots.map((s) => ({ time: formatTime(s.startHour) }))}
          value={slot ? formatTime(slot) : null}
          onChange={(time) => {
            const picked = slots.find((s) => formatTime(s.startHour) === time);
            if (picked) setSlot({ key: slotKey, start: picked.startHour });
          }}
        />
      )}

      <TextField label="Not (isteğe bağlı)" value={notes} onChangeText={setNotes} placeholder="İşletmeye iletmek istediğiniz not" />

      <View style={styles.info}>
        <Icon icon={Info} size={18} color={colors.textMuted} />
        <AppText variant="note" color={colors.textMuted} style={styles.fill}>
          İşletme onayladığında Randevularım ekranında görürsünüz. Randevu saatine kadar iptal edebilirsiniz.
        </AppText>
      </View>

      <Sheet visible={choosingService} onClose={() => setChoosingService(false)} title="Hizmet seçin">
        <ScrollView style={styles.sheetList}>
          <ListGroup>
            {business.services.map((s) => (
              <ServiceRow
                key={s.no}
                name={s.name}
                duration={s.duration}
                price={s.price}
                selected={s.no === serviceId}
                onPress={() => {
                  setServiceId(s.no);
                  setChoosingService(false);
                }}
              />
            ))}
          </ListGroup>
        </ScrollView>
      </Sheet>
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.xl },
  error: { marginBottom: spacing.md },
  service: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  info: { flexDirection: 'row', gap: 10 },
  sheetList: { maxHeight: 420 },
});
