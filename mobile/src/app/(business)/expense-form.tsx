import { router } from 'expo-router';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Chip, FormScreen, TextField, WeekPicker } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { formatDateLong, today } from '@/utils/format';

const CATEGORIES = ['Kira', 'Malzeme', 'Fatura', 'Maaş', 'Vergi', 'Diğer'];

export default function ExpenseFormScreen() {
  const { colors } = useTheme();
  const [amount, setAmount] = useState('');
  const [category, setCategory] = useState(CATEGORIES[0]);
  const [description, setDescription] = useState('');
  const [date, setDate] = useState(today());
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function save() {
    const value = Number(amount.replace(',', '.'));
    if (!Number.isFinite(value) || value <= 0) return setError('Geçerli bir tutar giriniz.');
    setSaving(true);
    setError(null);
    try {
      await api.myBusiness.addExpense({ date, amount: value, category, description: description.trim() || undefined });
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  return (
    <FormScreen title="Gider ekle" submitTitle="Gideri ekle" onSubmit={save} saving={saving} error={error}>
      <TextField label="Tutar (₺)" value={amount} onChangeText={setAmount} keyboardType="decimal-pad" placeholder="0" autoFocus />
      <View style={styles.group}>
        <AppText variant="label" color={colors.textSecondary}>
          Kategori
        </AppText>
        <View style={styles.chips}>
          {CATEGORIES.map((cat) => (
            <Chip key={cat} label={cat} showCheck selected={cat === category} onPress={() => setCategory(cat)} />
          ))}
        </View>
      </View>
      <View style={styles.group}>
        <WeekPicker title="Tarih" tone="business" value={date} onChange={setDate} weeksBefore={5} weeksAfter={1} />
        <AppText variant="caption" color={colors.textMuted}>
          {`Seçilen gün: ${formatDateLong(date)}`}
        </AppText>
      </View>
      <TextField label="Açıklama" value={description} onChangeText={setDescription} placeholder="İsteğe bağlı" maxLength={200} />
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
});
