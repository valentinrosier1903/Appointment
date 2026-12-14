import { router, useLocalSearchParams } from 'expo-router';
import { useEffect, useState } from 'react';

import { api } from '@/api';
import { Button, Chip, confirm, ErrorBanner, LoadingView, notify, Row, Screen, SectionHeader, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';

const DURATIONS = [15, 30, 45, 60, 90, 120];

export default function ServiceFormScreen() {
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

  if (loading) return <LoadingView />;

  return (
    <Screen edges={[]}>
      {error ? <ErrorBanner message={error} /> : null}
      <TextField label="Hizmet adı" value={form.name} onChangeText={set('name')} placeholder="örn. Saç kesimi" />
      <TextField label="Açıklama" value={form.description} onChangeText={set('description')} multiline placeholder="İsteğe bağlı" />
      <TextField label="Fiyat (₺)" value={form.price} onChangeText={set('price')} keyboardType="decimal-pad" placeholder="0" />

      <SectionHeader title="Süre (dakika)" />
      <Row style={{ flexWrap: 'wrap', marginBottom: Spacing.md }}>
        {DURATIONS.map((d) => (
          <Chip key={d} label={`${d} dk`} selected={form.duration === String(d)} onPress={() => set('duration')(String(d))} />
        ))}
      </Row>
      <TextField label="Özel süre" value={form.duration} onChangeText={set('duration')} keyboardType="number-pad" />
      <TextField label="Sıra (listede görünme sırası)" value={form.order} onChangeText={set('order')} keyboardType="number-pad" />

      <Button title={serviceId ? 'Kaydet' : 'Hizmeti ekle'} onPress={save} loading={saving} />
      {serviceId ? <Button title="Hizmeti sil" variant="danger" icon="trash-outline" onPress={remove} style={{ marginTop: Spacing.md }} /> : null}
    </Screen>
  );
}
