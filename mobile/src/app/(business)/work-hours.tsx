import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { Pressable, Switch, Text, View } from 'react-native';

import { api, type WorkHour } from '@/api';
import { AppText, Button, Card, ErrorBanner, LoadingView, Row, Screen } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { dayName, formatTime } from '@/utils/format';

const STEP = 30; // dakika

function shift(time: string, minutes: number): string {
  const [h, m] = time.split(':').map(Number);
  const total = Math.min(Math.max(h * 60 + m + minutes, 0), 23 * 60 + 30);
  return `${String(Math.floor(total / 60)).padStart(2, '0')}:${String(total % 60).padStart(2, '0')}:00`;
}

function TimeStepper({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  const c = useTheme();
  const btn = (label: string, delta: number) => (
    <Pressable onPress={() => onChange(shift(value, delta))} hitSlop={6} style={{ paddingHorizontal: 10, paddingVertical: 6 }}>
      <Text style={{ color: c.primary, fontSize: 18, fontWeight: '700' }}>{label}</Text>
    </Pressable>
  );
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', borderWidth: 1, borderColor: c.border, borderRadius: Radius.sm }}>
      {btn('−', -STEP)}
      <Text style={{ color: c.text, fontWeight: '700', fontVariant: ['tabular-nums'], minWidth: 46, textAlign: 'center' }}>{formatTime(value)}</Text>
      {btn('+', STEP)}
    </View>
  );
}

export default function WorkHoursScreen() {
  const c = useTheme();
  const [hours, setHours] = useState<WorkHour[] | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.myBusiness.workHours().then(setHours).catch((e) => setError(errorMessage(e)));
  }, []);

  const update = (i: number, patch: Partial<WorkHour>) => setHours((list) => list!.map((h, idx) => (idx === i ? { ...h, ...patch } : h)));

  async function save() {
    if (!hours) return;
    const invalid = hours.find((h) => h.isActive && h.startHour >= h.endHour);
    if (invalid) return setError(`${dayName(invalid.dayOfWeek)}: açılış saati kapanıştan önce olmalı.`);
    setSaving(true);
    setError(null);
    try {
      await api.myBusiness.saveWorkHours(hours);
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  if (!hours) return error ? <Screen edges={[]}><ErrorBanner message={error} /></Screen> : <LoadingView />;

  return (
    <Screen edges={[]} footer={<Button title="Kaydet" onPress={save} loading={saving} />}>
      {error ? <ErrorBanner message={error} /> : null}
      <AppText variant="caption" style={{ marginBottom: Spacing.md }}>
        Müşteriler yalnızca açık olduğunuz saatler içinde randevu alabilir.
      </AppText>
      {hours.map((h, i) => (
        <Card key={h.dayOfWeek} style={{ marginBottom: Spacing.sm, paddingVertical: Spacing.md }}>
          <Row style={{ justifyContent: 'space-between' }}>
            <AppText style={{ fontWeight: '700' }}>{dayName(h.dayOfWeek)}</AppText>
            <Row gap={Spacing.sm}>
              <AppText variant="caption">{h.isActive ? 'Açık' : 'Kapalı'}</AppText>
              <Switch value={h.isActive} onValueChange={(v) => update(i, { isActive: v })} trackColor={{ true: c.primary, false: c.border }} />
            </Row>
          </Row>
          {h.isActive ? (
            <Row gap={Spacing.sm} style={{ marginTop: Spacing.sm }}>
              <TimeStepper value={h.startHour} onChange={(v) => update(i, { startHour: v })} />
              <AppText variant="caption">–</AppText>
              <TimeStepper value={h.endHour} onChange={(v) => update(i, { endHour: v })} />
            </Row>
          ) : null}
        </Card>
      ))}
    </Screen>
  );
}
