import { House, MapPin, User } from 'lucide-react-native';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, StyleSheet, View } from 'react-native';

import { api, API_URL, type Customer } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { RoleSwitchSection, ThemeSection } from '@/components/preferences';
import { AccountSection } from '@/components/profile-section';
import { AppText, Avatar, Button, Card, ErrorBanner, ListGroup, LoadingView, notify, PhoneField, Screen, ScreenHeader, Section, SwitchRow, TextField } from '@/components/ui';
import { errorMessage, useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { countryByDial, formatPhone, isCompletePhone } from '@/utils/phone';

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
    <Section title="Bilgilerim">
      <View style={styles.form}>
        <TextField label="Ad soyad" icon={User} value={form.name} onChangeText={(name) => setForm((f) => ({ ...f, name }))} />
        <PhoneField
          country={country}
          value={form.mobileNo}
          onChange={(mobileNo, next) => {
            setCountry(next);
            setForm((f) => ({ ...f, mobileNo }));
          }}
        />
        <TextField label="Şehir" icon={MapPin} value={form.city} onChangeText={(city) => setForm((f) => ({ ...f, city }))} />
        <TextField label="Adres" icon={House} value={form.address} multiline onChangeText={(address) => setForm((f) => ({ ...f, address }))} />
        <Button title="Kaydet" onPress={save} loading={saving} />
      </View>
    </Section>
  );
}

/** Duyurular kapatılabilir; randevu bildirimleri her zaman gelir. */
function AnnouncementPreference({ customer }: { customer: Customer }) {
  const [enabled, setEnabled] = useState(customer.announcementsEnabled);

  async function change(next: boolean) {
    setEnabled(next);
    try {
      await api.customer.setAnnouncements(next);
    } catch (e) {
      setEnabled(!next);
      notify('Kaydedilemedi', errorMessage(e));
    }
  }

  return (
    <Section title="Bildirimler">
      <ListGroup>
        <SwitchRow title="İşletme duyuruları" subtitle="Kampanya ve haberler. Randevu bildirimleri her zaman gelir." value={enabled} onChange={(v) => void change(v)} />
      </ListGroup>
    </Section>
  );
}

export default function CustomerProfileScreen() {
  const { colors } = useTheme();
  const { data, loading, error, refresh } = useApi(() => api.customer.me());

  return (
    <KeyboardAvoidingView style={[styles.fill, { backgroundColor: colors.bg }]} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen>
        <ScreenHeader title="Profil" subtitle="Hesabınız ve tercihleriniz" />
        <View style={styles.sections}>
          {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
          {loading ? <LoadingView /> : null}
          {data ? (
            <Card style={styles.user}>
              <Avatar name={data.name} size={64} />
              <View style={styles.fill}>
                <AppText variant="section">{data.name}</AppText>
                {[data.email, data.mobileNo ? formatPhone(data.phoneCountryCode, data.mobileNo) : null].filter(Boolean).map((line) => (
                  <AppText key={line} variant="caption" color={colors.textMuted} numberOfLines={1}>
                    {line}
                  </AppText>
                ))}
              </View>
            </Card>
          ) : null}
          {data && !data.mobileNo ? (
            <ErrorBanner message="Telefon numaranız eksik. İşletmelerin size ulaşabilmesi için aşağıdan ekleyip kaydedin." />
          ) : null}

          <RoleSwitchSection />
          {data ? <AnnouncementPreference key={`duyuru-${data.no}`} customer={data} /> : null}
          <ThemeSection />
          {data ? <ProfileForm key={data.no} customer={data} /> : null}
          <AccountSection />

          {__DEV__ ? (
            <AppText variant="small" color={colors.textMuted} style={styles.dev}>
              {`API: ${API_URL}`}
            </AppText>
          ) : null}
        </View>
      </Screen>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  sections: { gap: spacing.xl },
  form: { gap: spacing.md },
  user: { flexDirection: 'row', alignItems: 'center', gap: 14 },
  dev: { textAlign: 'center' },
});
