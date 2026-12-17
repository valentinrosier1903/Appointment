import { router, useLocalSearchParams } from 'expo-router';
import { Trash2 } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Button, Chip, confirm, FormScreen, notify, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';

const DURATIONS = [15, 30, 45, 60, 90, 120];

export default function ServiceFormScreen() {
  const { colors } = useTheme();
  const { id } = useLocalSearchParams<{ id?: string }>();
  const serviceId = id ? Number(id) : undefined;
  const [form, setForm] = useState({ name: '', description: '', price: '', duration: '30', order: '0' });
  const [loading, setLoading] = useState(!!serviceId);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!serviceId) return;
    api.myBusiness
      .services()
      .then((list) => {
        const s = list.find((x) => x.no === serviceId);
        if (s) setForm({ name: s.name, description: s.description ?? '', price: String(s.price), duration: String(s.duration), order: String(s.order) });
      })
      .catch((e) => setError(errorMessage(e)))
      .finally(() => setLoading(false));
  }, [serviceId]);

  const set = (key: keyof typeof form) => (value: string) => setForm((f) => ({ ...f, [key]: value }));

  async function save() {
    const price = Number(form.price.replace(',', '.'));
    const duration = Number(form.duration);
    if (!form.name.trim()) return setError('Hizmet adı zorunludur.');
    if (!Number.isFinite(price) || price < 0) return setError('Geçerli bir fiyat giriniz.');
    if (!Number.isInteger(duration) || duration < 5 || duration > 600) return setError('Süre 5–600 dakika arasında olmalıdır.');

    setSaving(true);
    setError(null);
    const body = { name: form.name.trim(), description: form.description.trim() || undefined, price, duration, order: Number(form.order) || 0 };
    try {
      if (serviceId) await api.myBusiness.updateService(serviceId, body);
      else await api.myBusiness.createService(body);
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  async function remove() {
    if (!serviceId || !(await confirm('Hizmeti sil', `"${form.name}" silinsin mi? Mevcut randevular etkilenmez.`, 'Sil', true))) return;
    try {
      await api.myBusiness.deleteService(serviceId);
      router.back();
    } catch (e) {
      notify('Silinemedi', errorMessage(e));
    }
  }

  return (
    <FormScreen
      title={serviceId ? 'Hizmeti düzenle' : 'Yeni hizmet'}
      submitTitle={serviceId ? 'Kaydet' : 'Hizmeti ekle'}
      onSubmit={save}
      saving={saving}
      loading={loading}
      error={error}>
      <TextField label="Hizmet adı" value={form.name} onChangeText={set('name')} placeholder="örn. Saç kesimi" />
      <TextField label="Fiyat (₺)" value={form.price} onChangeText={set('price')} keyboardType="decimal-pad" placeholder="0" />
      <View style={styles.group}>
        <AppText variant="label" color={colors.textSecondary}>
          Süre
        </AppText>
        <View style={styles.chips}>
          {DURATIONS.map((d) => (
            <Chip key={d} label={`${d} dk`} showCheck selected={form.duration === String(d)} onPress={() => set('duration')(String(d))} />
          ))}
        </View>
      </View>
      <TextField label="Özel süre (dakika)" value={form.duration} onChangeText={set('duration')} keyboardType="number-pad" />
      <TextField label="Açıklama" value={form.description} onChangeText={set('description')} multiline placeholder="İsteğe bağlı" />
      <TextField label="Listedeki sırası" value={form.order} onChangeText={set('order')} keyboardType="number-pad" />
      {serviceId ? <Button title="Hizmeti sil" variant="danger" icon={Trash2} onPress={remove} /> : null}
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  group: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
});
