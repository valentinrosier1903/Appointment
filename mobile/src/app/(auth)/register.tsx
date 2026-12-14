import { router, useLocalSearchParams } from 'expo-router';
import { useEffect, useState } from 'react';
import { KeyboardAvoidingView, Platform, View } from 'react-native';

import { api, ApiError, type Role, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, Chip, ChipScroller, ErrorBanner, IconButton, Row, Screen, Segmented, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';

type Errors = Record<string, string | undefined>;

export default function RegisterScreen() {
  const c = useTheme();
  const params = useLocalSearchParams<{ role?: Role }>();
  const { registerBusiness, registerCustomer } = useAuth();
  const [role, setRole] = useState<Role>(params.role === 'Business' ? 'Business' : 'Customer');
  const [sectors, setSectors] = useState<Sector[]>([]);
  const [form, setForm] = useState({
    name: '',
    email: '',
    phone: '',
    password: '',
    authorisedName: '',
    city: '',
    sectorId: 0,
  });
  const [errors, setErrors] = useState<Errors>({});
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    api.sectors().then(setSectors).catch(() => setSectors([]));
  }, []);

  const set = (key: keyof typeof form) => (value: string | number) => setForm((f) => ({ ...f, [key]: value }));

  function validate(): boolean {
    const e: Errors = {};
    if (!form.name.trim()) e.name = role === 'Business' ? 'İşletme adı zorunludur.' : 'Ad soyad zorunludur.';
    if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) e.email = 'Geçerli bir e-posta giriniz.';
    if (!form.phone.trim()) e.phone = 'Telefon zorunludur.';
    if (form.password.length < 6) e.password = 'Şifre en az 6 karakter olmalıdır.';
    if (role === 'Business') {
      if (!form.authorisedName.trim()) e.authorisedName = 'Yetkili adı zorunludur.';
      if (!form.sectorId) e.sectorId = 'Sektör seçiniz.';
    }
    setErrors(e);
    return Object.keys(e).length === 0;
  }

  async function submit() {
    if (!validate()) return;
    setLoading(true);
    setError(null);
    try {
      if (role === 'Business') {
        await registerBusiness({
          name: form.name.trim(),
          businessSectorId: form.sectorId,
          mail: form.email.trim(),
          phoneCountryCode: '+90',
          phoneNumber: form.phone.trim(),
          authorisedName: form.authorisedName.trim(),
          password: form.password,
          city: form.city.trim() || undefined,
        });
      } else {
        await registerCustomer({
          name: form.name.trim(),
          email: form.email.trim(),
          mobileNo: form.phone.trim(),
          password: form.password,
        });
      }
    } catch (e) {
      if (e instanceof ApiError) {
        setError(e.message);
        if (e.errors) {
          const mapped: Errors = {};
          for (const [k, v] of Object.entries(e.errors)) mapped[k === 'mail' ? 'email' : k === 'mobileNo' || k === 'phoneNumber' ? 'phone' : k] = v[0];
          setErrors(mapped);
        }
      } else setError('Bir hata oluştu.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <KeyboardAvoidingView style={{ flex: 1 }} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen edges={['top', 'bottom']}>
        <Row style={{ marginBottom: Spacing.lg }}>
          <IconButton icon="chevron-back" onPress={() => (router.canGoBack() ? router.back() : router.replace('/login'))} />
          <AppText variant="title">Kayıt ol</AppText>
        </Row>

        <Segmented
          value={role}
          onChange={setRole}
          options={[
            { value: 'Customer', label: 'Müşteriyim' },
            { value: 'Business', label: 'İşletmeyim' },
          ]}
        />
        <AppText variant="caption" style={{ marginVertical: Spacing.md }}>
          {role === 'Business'
            ? 'İşletmenizi ekleyin; hizmetlerinizi, çalışanlarınızı ve randevularınızı yönetin.'
            : 'İşletmeleri keşfedin ve saniyeler içinde randevu alın.'}
        </AppText>

        {error ? <ErrorBanner message={error} /> : null}

        <TextField
          label={role === 'Business' ? 'İşletme adı' : 'Ad soyad'}
          icon={role === 'Business' ? 'storefront-outline' : 'person-outline'}
          value={form.name}
          onChangeText={set('name')}
          error={errors.name}
        />

        {role === 'Business' ? (
          <View style={{ marginBottom: Spacing.md }}>
            <AppText variant="caption" style={{ marginBottom: 6, fontWeight: '600' }}>
              Sektör
            </AppText>
            <ChipScroller>
              {sectors.map((s) => (
                <Chip key={s.no} label={s.name} selected={form.sectorId === s.no} onPress={() => set('sectorId')(s.no)} />
              ))}
            </ChipScroller>
            {errors.sectorId ? (
              <AppText variant="caption" color={c.danger} style={{ marginTop: 4 }}>
                {errors.sectorId}
              </AppText>
            ) : null}
          </View>
        ) : null}

        {role === 'Business' ? (
          <TextField label="Yetkili adı soyadı" icon="person-outline" value={form.authorisedName} onChangeText={set('authorisedName')} error={errors.authorisedName} />
        ) : null}

        <TextField
          label="E-posta"
          icon="mail-outline"
          value={form.email}
          onChangeText={set('email')}
          autoCapitalize="none"
          keyboardType="email-address"
          error={errors.email}
        />
        <TextField label="Telefon" icon="call-outline" value={form.phone} onChangeText={set('phone')} keyboardType="phone-pad" placeholder="5xx xxx xx xx" error={errors.phone} />
        {role === 'Business' ? <TextField label="Şehir" icon="location-outline" value={form.city} onChangeText={set('city')} /> : null}
        <TextField label="Şifre" icon="lock-closed-outline" value={form.password} onChangeText={set('password')} secureTextEntry error={errors.password} />

        <Button title="Hesap oluştur" onPress={submit} loading={loading} style={{ marginTop: Spacing.sm }} />
      </Screen>
    </KeyboardAvoidingView>
  );
}
