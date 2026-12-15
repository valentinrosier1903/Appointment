import { useState } from 'react';
import { View } from 'react-native';

import { api, API_URL, type Customer } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AccountSection } from '@/components/profile-section';
import { PhoneField } from '@/components/phone-field';
import { RoleSwitchHeroButton, RoleSwitchSection, ThemeSection } from '@/components/preferences';
import { AppText, Avatar, Button, Card, ErrorBanner, Hero, LoadingView, notify, Row, Screen, SectionHeader, TextField } from '@/components/ui';
import { countryByDial, formatPhone, isCompletePhone } from '@/utils/phone';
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
  const [country, setCountry] = useState(countryByDial(customer.phoneCountryCode));
  const [saving, setSaving] = useState(false);

  async function save() {
    if (!isCompletePhone(form.mobileNo, country)) {
      notify('Telefon numarasını eksiksiz giriniz.');
      return;
    }
    setSaving(true);
    try {
      const updated = await api.customer.update({
        name: form.name,
        phoneCountryCode: country.dial,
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
      <TextField label="Ad soyad" icon="person-outline" value={form.name} onChangeText={(name) => setForm((f) => ({ ...f, name }))} />
      <PhoneField
        country={country}
        value={form.mobileNo}
        onChange={(mobileNo, next) => {
          setCountry(next);
          setForm((f) => ({ ...f, mobileNo }));
        }}
      />
      <TextField label="Şehir" icon="business-outline" value={form.city} onChangeText={(city) => setForm((f) => ({ ...f, city }))} />
      <TextField label="Adres" value={form.address} multiline onChangeText={(address) => setForm((f) => ({ ...f, address }))} />
      <Button title="Kaydet" onPress={save} loading={saving} />
    </>
  );
}

export default function CustomerProfileScreen() {
  const { data, loading, error, refresh } = useApi(() => api.customer.me());

  if (loading) return <LoadingView />;

  return (
    <Screen hero={<Hero title="Profil" subtitle="Hesabınız ve tercihleriniz" right={<RoleSwitchHeroButton />} />}>
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {data ? (
        <Card>
          <Row gap={Spacing.md}>
            <Avatar name={data.name} size={56} />
            <View style={{ flex: 1 }}>
              <AppText variant="heading">{data.name}</AppText>
              <AppText variant="caption">{data.email}</AppText>
              <AppText variant="caption">{formatPhone(data.phoneCountryCode, data.mobileNo)}</AppText>
            </View>
          </Row>
        </Card>
      ) : null}

      {data && !data.mobileNo ? (
        <ErrorBanner message="Telefon numaranız eksik. İşletmelerin size ulaşabilmesi için aşağıdan ekleyip kaydedin." />
      ) : null}

      <RoleSwitchSection />
      <ThemeSection />

      {data ? <ProfileForm key={data.no} customer={data} /> : null}

      <AccountSection />
      <AppText variant="caption" style={{ textAlign: 'center', marginBottom: Spacing.lg }}>
        API: {API_URL}
      </AppText>
    </Screen>
  );
}
