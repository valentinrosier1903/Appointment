import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { View } from 'react-native';

import { api, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, Chip, ChipScroller, ErrorBanner, LoadingView, Screen, SectionHeader, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';

export default function BusinessEditScreen() {
  const { updateUserName } = useAuth();
  const [sectors, setSectors] = useState<Sector[]>([]);
  const [form, setForm] = useState<Record<string, string>>({});
  const [sectorId, setSectorId] = useState(0);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.sectors(), api.myBusiness.get()])
      .then(([s, b]) => {
        setSectors(s);
        setSectorId(b.businessSectorId);
        setForm({
          name: b.name,
          authorisedName: b.authorisedName,
          phoneCountryCode: b.phoneCountryCode,
          phoneNumber: b.phoneNumber,
          address: b.info.address ?? '',
          city: b.info.city ?? '',
          region: b.info.region ?? '',
          notes: b.info.notes ?? '',
        });
      })
      .catch((e) => setError(errorMessage(e)))
      .finally(() => setLoading(false));
  }, []);

  const field = (key: string, label: string, extra: object = {}) => (
    <TextField label={label} value={form[key] ?? ''} onChangeText={(v) => setForm((f) => ({ ...f, [key]: v }))} {...extra} />
  );

  async function save() {
    setSaving(true);
    setError(null);
    try {
      const updated = await api.myBusiness.update({
        name: form.name.trim(),
        businessSectorId: sectorId,
        phoneCountryCode: form.phoneCountryCode.trim() || '+90',
        phoneNumber: form.phoneNumber.trim(),
        authorisedName: form.authorisedName.trim(),
      });
      await api.myBusiness.updateInfo({
        address: form.address.trim() || null,
        city: form.city.trim() || null,
        region: form.region.trim() || null,
        notes: form.notes.trim() || null,
      });
      updateUserName(updated.name);
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  if (loading) return <LoadingView />;

  return (
    <Screen edges={[]} footer={<Button title="Kaydet" onPress={save} loading={saving} />}>
      {error ? <ErrorBanner message={error} /> : null}
      {field('name', 'İşletme adı')}
      <View style={{ marginBottom: Spacing.md }}>
        <AppText variant="caption" style={{ marginBottom: 6, fontWeight: '600' }}>
          Sektör
        </AppText>
        <ChipScroller>
          {sectors.map((s) => (
            <Chip key={s.no} label={s.name} selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
          ))}
        </ChipScroller>
      </View>
      {field('authorisedName', 'Yetkili adı')}
      {field('phoneNumber', 'Telefon', { keyboardType: 'phone-pad' })}

      <SectionHeader title="Adres" />
      {field('address', 'Adres', { multiline: true })}
      {field('city', 'Şehir')}
      {field('region', 'İlçe')}
      {field('notes', 'Müşterilere not', { multiline: true, placeholder: 'örn. Otopark mevcuttur' })}
    </Screen>
  );
}
