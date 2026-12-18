import { Redirect } from 'expo-router';
import { Store } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, ApiError, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { CityFields } from '@/components/city-fields';
import { AppText, Chip, FormScreen, InfoNote, PhoneField, TextField } from '@/components/ui';
import { spacing, useTheme } from '@/theme';
import { DEFAULT_COUNTRY, isCompletePhone, type Country } from '@/utils/phone';

type Errors = Record<string, string | undefined>;

/**
 * Giriş yapmış kullanıcının hesabına işletme açması. Ayrı hesap ya da şifre yoktur:
 * işletme aynı hesaba bağlanır ve açılınca işletme moduna geçilir (ana ekrana yönlendirme kök yerleşimden gelir).
 */
export default function OpenBusinessScreen() {
  const { colors } = useTheme();
  const { user, openBusiness } = useAuth();
  const [sectors, setSectors] = useState<Sector[]>([]);
  const [form, setForm] = useState({ name: '', phone: '', city: '', sectorId: 0 });
  const [country, setCountry] = useState<Country>(DEFAULT_COUNTRY);
  const [errors, setErrors] = useState<Errors>({});
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.sectors().then(setSectors).catch(() => setSectors([]));
  }, []);

  if (!user) return <Redirect href="/login" />;
  // İşletme açılınca (ya da zaten varsa) bu ekranda kalınmaz.
  if (user.modes.some((m) => m.role === 'Business')) return <Redirect href="/" />;

  const set = (key: keyof typeof form) => (value: string | number) => setForm((f) => ({ ...f, [key]: value }));

  async function save() {
    const e: Errors = {};
    if (!form.name.trim()) e.name = 'İşletme adı zorunludur.';
    if (!form.sectorId) e.sectorId = 'Sektör seçiniz.';
    if (!form.phone) e.phone = 'Telefon zorunludur.';
    else if (!isCompletePhone(form.phone, country)) e.phone = 'Telefon numarasını eksiksiz giriniz.';
    setErrors(e);
    if (Object.keys(e).length > 0) return;

    setSaving(true);
    setError(null);
    try {
      await openBusiness({
        name: form.name.trim(),
        businessSectorId: form.sectorId,
        phoneCountryCode: country.dial,
        phoneNumber: form.phone,
        city: form.city.trim() || undefined,
      });
    } catch (err) {
      setSaving(false);
      if (err instanceof ApiError) {
        setError(err.message);
        if (err.errors) {
          const mapped: Errors = {};
          for (const [k, v] of Object.entries(err.errors)) mapped[k === 'phoneNumber' ? 'phone' : k === 'businessSectorId' ? 'sectorId' : k] = v[0];
          setErrors(mapped);
        }
      } else setError('Bir hata oluştu.');
    }
  }

  return (
    <FormScreen title="İşletme hesabı aç" subtitle="Hizmetlerinizi, ekibinizi ve randevularınızı yönetin." submitTitle="İşletmeyi aç" onSubmit={save} saving={saving} error={error}>
      <InfoNote>{`İşletmeniz bu hesaba (${user.email}) bağlanır. Aynı e-posta ve şifreyle giriş yapar, istediğiniz zaman müşteri moduna dönersiniz.`}</InfoNote>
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
      <PhoneField
        label="İşletme telefonu"
        country={country}
        value={form.phone}
        error={errors.phone}
        onChange={(digits, nextCountry) => {
          setCountry(nextCountry);
          set('phone')(digits);
        }}
      />
      <CityFields city={form.city} onCityChange={set('city')} placeholder="İl seçin (isteğe bağlı)" error={errors.city} />
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  sectors: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
});
