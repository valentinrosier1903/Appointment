import * as Location from 'expo-location';
import { router, useLocalSearchParams } from 'expo-router';
import { CircleAlert, CircleCheck, LocateFixed, Search, Store, Trash2, User } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { Platform, StyleSheet, View } from 'react-native';

import { api, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppMap } from '@/components/app-map';
import { CityFields } from '@/components/city-fields';
import { AppText, Button, Card, Chip, FormScreen, Icon, notify, PhoneField, Section, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { DEFAULT_CENTER, requestLocation, type Coords } from '@/hooks/use-location';
import { spacing, useTheme } from '@/theme';
import { countryByDial, DEFAULT_COUNTRY, isCompletePhone, type Country } from '@/utils/phone';

/** İşletme bilgileri; `section=location` ile yalnızca haritadaki konum düzenlenir. */
export default function BusinessEditScreen() {
  const { colors } = useTheme();
  const locationOnly = useLocalSearchParams<{ section?: string }>().section === 'location';
  const { updateUserName } = useAuth();
  const [sectors, setSectors] = useState<Sector[]>([]);
  const [form, setForm] = useState<Record<string, string>>({});
  const [country, setCountry] = useState<Country>(DEFAULT_COUNTRY);
  const [sectorId, setSectorId] = useState(0);
  const [coords, setCoords] = useState<Coords | null>(null);
  const [mapCenter, setMapCenter] = useState<Coords>(DEFAULT_CENTER);
  const [locating, setLocating] = useState<'gps' | 'address' | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.sectors(), api.myBusiness.get()])
      .then(([s, b]) => {
        setSectors(s);
        setSectorId(b.businessSectorId);
        setCountry(countryByDial(b.phoneCountryCode));
        setForm({
          name: b.name,
          authorisedName: b.authorisedName,
          phoneNumber: b.phoneNumber,
          address: b.info.address ?? '',
          city: b.info.city ?? '',
          region: b.info.region ?? '',
          notes: b.info.notes ?? '',
        });
        if (b.info.latitude != null && b.info.longitude != null) {
          const saved = { latitude: b.info.latitude, longitude: b.info.longitude };
          setCoords(saved);
          setMapCenter(saved);
        }
      })
      .catch((e) => setError(errorMessage(e)))
      .finally(() => setLoading(false));
  }, []);

  const field = (key: string, label: string, extra: object = {}) => (
    <TextField label={label} value={form[key] ?? ''} onChangeText={(v) => setForm((f) => ({ ...f, [key]: v }))} {...extra} />
  );

  function place(next: Coords) {
    setCoords(next);
    setMapCenter(next);
  }

  async function useCurrentLocation() {
    setLocating('gps');
    const current = await requestLocation();
    setLocating(null);
    if (current) place(current);
    else notify('Konum alınamadı', 'Konum iznini kontrol edin ya da haritaya dokunarak konumu elle seçin.');
  }

  async function findFromAddress() {
    const query = [form.address, form.region, form.city].map((x) => x?.trim()).filter(Boolean).join(', ');
    if (!query) {
      notify('Önce adres ve şehir bilgisini girin.');
      return;
    }
    setLocating('address');
    try {
      const results = await Location.geocodeAsync(query);
      if (results.length) place({ latitude: results[0].latitude, longitude: results[0].longitude });
      else notify('Adres bulunamadı', 'Haritaya dokunarak konumu elle seçebilirsiniz.');
    } catch {
      notify('Adres bulunamadı', 'Haritaya dokunarak konumu elle seçebilirsiniz.');
    } finally {
      setLocating(null);
    }
  }

  async function save() {
    if (!locationOnly && !isCompletePhone(form.phoneNumber, country)) {
      setError('Telefon numarasını eksiksiz giriniz.');
      return;
    }
    setSaving(true);
    setError(null);
    try {
      const updated = await api.myBusiness.update({
        name: form.name.trim(),
        businessSectorId: sectorId,
        phoneCountryCode: country.dial,
        phoneNumber: form.phoneNumber,
        authorisedName: form.authorisedName.trim(),
      });
      await api.myBusiness.updateInfo({
        address: form.address.trim() || null,
        city: form.city.trim() || null,
        region: form.region.trim() || null,
        notes: form.notes.trim() || null,
        latitude: coords?.latitude ?? null,
        longitude: coords?.longitude ?? null,
      });
      updateUserName(updated.name);
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  if (locationOnly)
    return (
      <FormScreen title="Haritadaki konum" submitTitle="Konumu kaydet" onSubmit={save} saving={saving} loading={loading} ready={'name' in form} error={error}>
        <AppText color={colors.textMuted}>Haritaya dokunarak iğneyi işletmenizin yerine koyun.</AppText>
        <Card style={styles.map}>
          <AppMap center={mapCenter} radiusKm={coords ? 0.8 : 8} pin={coords} onPick={setCoords} />
        </Card>
        <View style={styles.status}>
          <Icon icon={coords ? CircleCheck : CircleAlert} color={coords ? colors.accent : colors.warningText} />
          <View style={styles.fill}>
            <AppText variant="cardTitle">{coords ? 'Konum seçildi' : 'Konum seçilmedi'}</AppText>
            <AppText variant="caption" color={colors.textMuted}>
              {coords
                ? `${coords.latitude.toFixed(5)}, ${coords.longitude.toFixed(5)} · iğneyi taşımak için haritaya dokunun`
                : 'Konum eklemezseniz müşteriler sizi haritada göremez.'}
            </AppText>
          </View>
        </View>
        <Button size="sm" variant="secondary" icon={LocateFixed} title="Mevcut konumum" loading={locating === 'gps'} onPress={useCurrentLocation} />
        {Platform.OS !== 'web' ? (
          <Button size="sm" variant="secondary" icon={Search} title="Adresten bul" loading={locating === 'address'} onPress={findFromAddress} />
        ) : null}
        {coords ? <Button size="sm" variant="danger" icon={Trash2} title="Konumu kaldır" onPress={() => setCoords(null)} /> : null}
      </FormScreen>
    );

  return (
    <FormScreen title="İşletme bilgileri" submitTitle="Kaydet" onSubmit={save} saving={saving} loading={loading} ready={'name' in form} error={error}>
      {field('name', 'İşletme adı', { icon: Store })}
      <View style={styles.group}>
        <AppText variant="label" color={colors.textSecondary}>
          Sektör
        </AppText>
        <View style={styles.chips}>
          {sectors.map((s) => (
            <Chip key={s.no} label={s.name} showCheck selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
          ))}
        </View>
      </View>
      {field('authorisedName', 'Yetkili adı', { icon: User })}
      <PhoneField
        country={country}
        value={form.phoneNumber ?? ''}
        onChange={(digits, next) => {
          setCountry(next);
          setForm((f) => ({ ...f, phoneNumber: digits }));
        }}
      />
      <View style={styles.address}>
        <Section title="Adres">
          <CityFields
            city={form.city ?? ''}
            district={form.region ?? ''}
            onCityChange={(city) => setForm((f) => ({ ...f, city }))}
            onDistrictChange={(region) => setForm((f) => ({ ...f, region }))}
          />
          {field('address', 'Açık adres', { multiline: true, placeholder: 'Mahalle, cadde, sokak, kapı no' })}
          {field('notes', 'Müşterilere not', { multiline: true, placeholder: 'örn. Otopark mevcuttur' })}
        </Section>
      </View>
    </FormScreen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  group: { gap: spacing.xs },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
  address: { marginTop: spacing.xs },
  map: { height: 320, padding: 0, overflow: 'hidden' },
  status: { flexDirection: 'row', gap: spacing.sm },
});
