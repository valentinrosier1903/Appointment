import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type WorkHour } from '@/api';
import { TimeRange } from '@/components/time-stepper';
import { FormScreen, InfoNote, ListGroup, SwitchRow } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing } from '@/theme';
import { dayName } from '@/utils/format';

export default function WorkHoursScreen() {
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

  return (
    <FormScreen title="Çalışma saatleri" submitTitle="Kaydet" onSubmit={save} saving={saving} loading={!hours && !error} ready={!!hours} error={error}>
      <InfoNote>Müşteriler yalnızca açık olduğunuz saatler içinde randevu alabilir.</InfoNote>
      <ListGroup>
        {hours?.map((h, i) => (
          <View key={h.dayOfWeek}>
            <SwitchRow title={dayName(h.dayOfWeek)} subtitle={h.isActive ? 'Açık' : 'Kapalı'} value={h.isActive} onChange={(v) => update(i, { isActive: v })} />
            {h.isActive ? (
              <View style={styles.hours}>
                <TimeRange labels={['Açılış', 'Kapanış']} start={h.startHour} end={h.endHour} onStart={(v) => update(i, { startHour: v })} onEnd={(v) => update(i, { endHour: v })} />
              </View>
            ) : null}
          </View>
        ))}
      </ListGroup>
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  hours: { paddingHorizontal: spacing.md, paddingBottom: spacing.md },
});
