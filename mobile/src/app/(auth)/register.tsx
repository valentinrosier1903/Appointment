import { useLocalSearchParams, router } from 'expo-router';
import { Lock, Mail, MapPin, Store, User } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { KeyboardAvoidingView, Platform, StyleSheet, View } from 'react-native';

import { api, ApiError, type Role, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { SocialButtons } from '@/components/social-buttons';
import { AppText, BottomActionBar, Button, Chip, ErrorBanner, PhoneField, Screen, ScreenHeader, Segmented, SelectField, TextField } from '@/components/ui';
import { radius, spacing, useTheme } from '@/theme';
import { CITIES } from '@/utils/cities';
import { DEFAULT_COUNTRY, isCompletePhone, type Country } from '@/utils/phone';

/** İşletme kaydının ilk adımındaki alanlar; hatası olan varsa o adıma dönülür. */
const FIRST_STEP = ['name', 'sectorId', 'phone', 'city'];

type Errors = Record<string, string | undefined>;

export default function RegisterScreen() {
  const { colors } = useTheme();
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
  const [country, setCountry] = useState<Country>(DEFAULT_COUNTRY);
  const [errors, setErrors] = useState<Errors>({});
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [step, setStep] = useState<1 | 2>(1);
  const business = role === 'Business';

  useEffect(() => {
    api.sectors().then(setSectors).catch(() => setSectors([]));
  }, []);

  const set = (key: keyof typeof form) => (value: string | number) => setForm((f) => ({ ...f, [key]: value }));

  /** İşletme kaydında yalnızca verilen adımın alanlarını, müşteride tümünü denetler. */
  function validate(): boolean {
    const e: Errors = {};
    if (!form.name.trim()) e.name = role === 'Business' ? 'İşletme adı zorunludur.' : 'Ad soyad zorunludur.';
    if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) e.email = 'Geçerli bir e-posta giriniz.';
    if (!form.phone) e.phone = 'Telefon zorunludur.';
    else if (!isCompletePhone(form.phone, country)) e.phone = 'Telefon numarasını eksiksiz giriniz.';
    if (form.password.length < 6) e.password = 'Şifre en az 6 karakter olmalıdır.';
    if (role === 'Business') {
      if (!form.authorisedName.trim()) e.authorisedName = 'Yetkili adı zorunludur.';
      if (!form.sectorId) e.sectorId = 'Sektör seçiniz.';
    }
    if (business && step === 1) for (const key of Object.keys(e)) if (!FIRST_STEP.includes(key)) delete e[key];
    setErrors(e);
    return Object.keys(e).length === 0;
  }

  function next() {
    setError(null);
    if (validate()) setStep(2);
  }

  function back() {
    if (business && step === 2) setStep(1);
    else if (router.canGoBack()) router.back();
    else router.replace('/login');
  }

  function changeRole(value: Role) {
    setRole(value);
    setStep(1);
    setErrors({});
    setError(null);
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
          phoneCountryCode: country.dial,
          phoneNumber: form.phone,
          authorisedName: form.authorisedName.trim(),
          password: form.password,
          city: form.city.trim() || undefined,
        });
      } else {
        await registerCustomer({
          name: form.name.trim(),
          email: form.email.trim(),
          phoneCountryCode: country.dial,
          mobileNo: form.phone,
          password: form.password,
        });
      }
    } catch (e) {
      if (e instanceof ApiError) {
        setError(e.message);
        if (e.errors) {
          const mapped: Errors = {};
          for (const [k, v] of Object.entries(e.errors)) mapped[k === 'mail' ? 'email' : k === 'mobileNo' || k === 'phoneNumber' ? 'phone' : k === 'businessSectorId' ? 'sectorId' : k] = v[0];
          setErrors(mapped);
          if (Object.keys(mapped).some((k) => FIRST_STEP.includes(k))) setStep(1);
        }
      } else setError('Bir hata oluştu.');
    } finally {
      setLoading(false);
    }
  }

  const email = (
    <TextField
      label="E-posta"
      icon={Mail}
      value={form.email}
      onChangeText={set('email')}
      autoCapitalize="none"
      autoComplete="email"
      keyboardType="email-address"
      placeholder="ornek@mail.com"
      error={errors.email}
    />
  );
  const phone = (
    <PhoneField
      label={business ? 'İşletme telefonu' : 'Telefon'}
      country={country}
      value={form.phone}
      error={errors.phone}
      onChange={(digits, nextCountry) => {
        setCountry(nextCountry);
        set('phone')(digits);
      }}
    />
  );
  const password = (
    <TextField label="Şifre" icon={Lock} value={form.password} onChangeText={set('password')} secureTextEntry autoComplete="new-password" placeholder="En az 6 karakter" error={errors.password} />
  );

  return (
    <KeyboardAvoidingView style={[styles.fill, { backgroundColor: colors.bg }]} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen
        edges={business ? ['top'] : ['top', 'bottom']}
        contentStyle={styles.content}
        footer={
          business ? (
            <BottomActionBar>
              {step === 1 ? <Button title="Devam et" onPress={next} /> : <Button title="Hesap oluştur" onPress={submit} loading={loading} />}
              {step === 1 ? (
                <AppText variant="caption" color={colors.textMuted} style={styles.nextStep}>
                  Sonraki adım: yetkili ve giriş bilgileri
                </AppText>
              ) : null}
            </BottomActionBar>
          ) : undefined
        }>
        <View>
          <ScreenHeader
            small
            onBack={back}
            right={
              business ? (
                <AppText variant="label" color={colors.textMuted}>
                  {`Adım ${step} / 2`}
                </AppText>
              ) : undefined
            }
          />
          {business ? (
            <View style={styles.progress}>
              <View style={[styles.bar, { backgroundColor: colors.accent }]} />
              <View style={[styles.bar, { backgroundColor: step === 2 ? colors.accent : colors.surfaceAlt }]} />
            </View>
          ) : null}
          <AppText variant="title" accessibilityRole="header" style={styles.title}>
            {business ? 'İşletmenizi ekleyin' : 'Hesap oluşturun'}
          </AppText>
          <AppText color={colors.textMuted}>
            {business
              ? step === 1
                ? 'Hizmetlerinizi, çalışanlarınızı ve randevularınızı tek yerden yönetin.'
                : 'Giriş yaparken kullanacağınız yetkili bilgilerini girin.'
              : 'İşletmeleri keşfedin ve saniyeler içinde randevu alın.'}
          </AppText>
        </View>

        {step === 1 ? (
          <Segmented
            value={role}
            onChange={changeRole}
            options={[
              { value: 'Customer', label: 'Müşteriyim', icon: User },
              { value: 'Business', label: 'İşletmeyim', icon: Store },
            ]}
          />
        ) : null}

        {error ? <ErrorBanner message={error} /> : null}

        {!business ? (
          <>
            <TextField label="Ad soyad" icon={User} value={form.name} onChangeText={set('name')} autoComplete="name" error={errors.name} />
            {email}
            {phone}
            {password}
            <Button title="Hesap oluştur" onPress={submit} loading={loading} />
            {/* İşletme kaydı sektör, telefon vb. ister; sosyal hesapla yalnızca müşteri hesabı açılır. */}
            <SocialButtons role="Customer" verb="kayıt ol" />
          </>
        ) : step === 1 ? (
          <>
            <TextField label="İşletme adı" icon={Store} value={form.name} onChangeText={set('name')} error={errors.name} />
            <View style={styles.sectors}>
              <AppText variant="label" color={colors.textSecondary}>
                Sektör
              </AppText>
              <View style={styles.chips}>
                {sectors.map((s) => (
                  <Chip key={s.no} label={s.name} showCheck selected={form.sectorId === s.no} onPress={() => set('sectorId')(s.no)} />
                ))}
              </View>
              {errors.sectorId ? (
                <AppText variant="caption" color={colors.dangerText}>
                  {errors.sectorId}
                </AppText>
              ) : null}
            </View>
            {phone}
            <SelectField label="Şehir" icon={MapPin} value={form.city} onChange={set('city')} options={CITIES} placeholder="Şehir seçin (isteğe bağlı)" error={errors.city} />
          </>
        ) : (
          <>
            <TextField label="Yetkili adı soyadı" icon={User} value={form.authorisedName} onChangeText={set('authorisedName')} error={errors.authorisedName} />
            {email}
            {password}
          </>
        )}
      </Screen>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.md },
  progress: { flexDirection: 'row', gap: 6, marginBottom: spacing.lg },
  bar: { flex: 1, height: 4, borderRadius: radius.pill },
  title: { marginBottom: 6 },
  nextStep: { textAlign: 'center', marginTop: spacing.xs },
  sectors: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
});
