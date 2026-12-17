import { Plus, Trash2 } from 'lucide-react-native';
import { useCallback, useEffect, useState } from 'react';

import { api, type EmployeeTimeOff } from '@/api';
import { errorMessage } from '@/hooks/use-api';
import { useTheme } from '@/theme';
import { formatDateLong, formatDateMedium, formatDateShort, formatTime, today } from '@/utils/format';
import { TimeRange } from './time-stepper';
import { AppText, Button, confirm, EmptyState, ErrorBanner, IconButton, ListGroup, ListRow, Section, TextField, WeekPicker } from './ui';

/**
 * Çalışanın randevu alamayacağı saat aralıkları (dışarıda işi, izni vb.).
 * Eklenen aralıkta müşterilere bu çalışan için saat gösterilmez.
 */
export function EmployeeTimeOffSection({ employeeId }: { employeeId: number }) {
  const { colors } = useTheme();
  const [items, setItems] = useState<EmployeeTimeOff[] | null>(null);
  const [date, setDate] = useState(today());
  const [start, setStart] = useState('12:00:00');
  const [end, setEnd] = useState('13:00:00');
  const [note, setNote] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const load = useCallback(
    () =>
      api.myBusiness
        .timeOffs(employeeId)
        .then(setItems)
        .catch((e) => {
          setItems([]);
          setError(errorMessage(e));
        }),
    [employeeId],
  );

  useEffect(() => {
    void load();
  }, [load]);

  async function add() {
    if (start >= end) return setError('Başlangıç saati bitiş saatinden önce olmalı.');
    setSaving(true);
    setError(null);
    try {
      await api.myBusiness.addTimeOff(employeeId, { date, startHour: start, endHour: end, note: note.trim() || undefined });
      setNote('');
      await load();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  async function remove(item: EmployeeTimeOff) {
    const label = `${formatDateLong(item.date)} ${formatTime(item.startHour)}–${formatTime(item.endHour)}`;
    if (!(await confirm('İzni sil', `${label} izni silinsin mi? Bu saatler yeniden randevuya açılır.`, 'Sil', true))) return;
    try {
      await api.myBusiness.deleteTimeOff(employeeId, item.no);
      await load();
    } catch (e) {
      setError(errorMessage(e));
    }
  }

  return (
    <>
      <Section title="İzin / dışarıda olduğu saatler">
        <AppText variant="caption" color={colors.textMuted}>
          Çalışanın gün içinde müsait olmadığı saat aralığını ekleyin; o aralıkta bu çalışana randevu verilmez.
        </AppText>
        {error ? <ErrorBanner message={error} /> : null}
        {items && items.length > 0 ? (
          <ListGroup>
            {items.map((item) => (
              <ListRow
                key={item.no}
                title={`${formatDateMedium(item.date)} · ${formatTime(item.startHour)}–${formatTime(item.endHour)}`}
                subtitle={item.note}
                right={<IconButton plain icon={Trash2} color={colors.textMuted} label={`${formatDateMedium(item.date)} iznini sil`} onPress={() => void remove(item)} />}
              />
            ))}
          </ListGroup>
        ) : items ? (
          <EmptyState message="Yaklaşan izin yok" />
        ) : null}
      </Section>

      <WeekPicker title="Yeni izin" tone="business" value={date} onChange={setDate} weeksAfter={4} />
      <TimeRange labels={['Başlangıç', 'Bitiş']} start={start} end={end} onStart={setStart} onEnd={setEnd} />
      <TextField label="İzin notu" value={note} onChangeText={setNote} placeholder="İsteğe bağlı, örn. Banka" maxLength={200} />
      <Button title={`İzin ekle · ${formatDateShort(date)}`} variant="secondary" icon={Plus} onPress={add} loading={saving} />
    </>
  );
}
