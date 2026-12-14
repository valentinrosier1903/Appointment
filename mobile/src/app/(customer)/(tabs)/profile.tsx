import { useState } from 'react';
import { View } from 'react-native';

import { api, API_URL, type Customer } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AccountSection } from '@/components/profile-section';
import { AppText, Avatar, Button, Card, ErrorBanner, LoadingView, notify, Row, Screen, SectionHeader, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage, useApi } from '@/hooks/use-api';

function ProfileForm({ customer }: { customer: Customer }) {
  const { updateUserName } = useAuth();
  const [form, setForm] = useState({
    name: customer.name,
    mobileNo: customer.mobileNo,
    city: customer.city ?? '',
    address: customer.address ?? '',
  });
  const [saving, setSaving] = useState(false);

  async function save() {
    setSaving(true);
    try {
      const updated = await api.customer.update({
        name: form.name,
        mobileNo: form.mobileNo,
        city: form.city || undefined,
        address: form.address || undefined,
      });
      updateUserName(updated.name);
      notify('Profiliniz güncellendi.');
    } catch (e) {
      notify('Kaydedilemedi', errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  return (
    <>
      <SectionHeader title="Bilgilerim" />
      <TextField label="Ad soyad" value={form.name} onChangeText={(name) => setForm((f) => ({ ...f, name }))} />
      <TextField label="Telefon" keyboardType="phone-pad" value={form.mobileNo} onChangeText={(mobileNo) => setForm((f) => ({ ...f, mobileNo }))} />
      <TextField label="Şehir" value={form.city} onChangeText={(city) => setForm((f) => ({ ...f, city }))} />
      <TextField label="Adres" value={form.address} multiline onChangeText={(address) => setForm((f) => ({ ...f, address }))} />
      <Button title="Kaydet" onPress={save} loading={saving} />
    </>
  );
}

export default function CustomerProfileScreen() {
  const { data, loading, error, refresh } = useApi(() => api.customer.me());

  if (loading) return <LoadingView />;

  return (
    <Screen>
      <AppText variant="title" style={{ marginBottom: Spacing.lg }}>
        Profil
      </AppText>
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {data ? (
        <Card>
          <Row gap={Spacing.md}>
            <Avatar name={data.name} size={56} />
            <View style={{ flex: 1 }}>
              <AppText variant="heading">{data.name}</AppText>
              <AppText variant="caption">{data.email}</AppText>
            </View>
          </Row>
        </Card>
      ) : null}

      {data ? <ProfileForm key={data.no} customer={data} /> : null}

      <AccountSection />
      <AppText variant="caption" style={{ textAlign: 'center', marginBottom: Spacing.lg }}>
        API: {API_URL}
      </AppText>
    </Screen>
  );
}
