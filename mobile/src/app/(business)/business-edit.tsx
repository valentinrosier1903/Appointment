import { Ionicons } from '@expo/vector-icons';
import * as Location from 'expo-location';
import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { Platform, View } from 'react-native';

import { api, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppMap } from '@/components/app-map';
import { PhoneField } from '@/components/phone-field';
import { AppText, Button, Card, Chip, ChipScroller, ErrorBanner, FieldLabel, LoadingView, notify, Row, Screen, SectionHeader, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { DEFAULT_CENTER, requestLocation, type Coords } from '@/hooks/use-location';
import { useTheme } from '@/hooks/use-theme';
import { countryByDial, DEFAULT_COUNTRY, isCompletePhone, type Country } from '@/utils/phone';
import { sectorIcon } from '@/utils/sector';

export default function BusinessEditScreen() {
  const c = useTheme();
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
    if (!isCompletePhone(form.phoneNumber, country)) {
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

  if (loading) return <LoadingView />;

  return (
    <Screen edges={[]} footer={<Button title="Kaydet" icon="checkmark" onPress={save} loading={saving} />}>
      {error ? <ErrorBanner message={error} /> : null}
      {field('name', 'İşletme adı', { icon: 'storefront-outline' })}
      <View style={{ marginBottom: Spacing.md }}>
        <FieldLabel>Sektör</FieldLabel>
        <ChipScroller>
          {sectors.map((s) => (
            <Chip key={s.no} icon={sectorIcon(s.name)} label={s.name} selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
          ))}
        </ChipScroller>
      </View>
      {field('authorisedName', 'Yetkili adı', { icon: 'person-outline' })}
      <PhoneField
        country={country}
        value={form.phoneNumber ?? ''}
        onChange={(digits, next) => {
          setCountry(next);
          setForm((f) => ({ ...f, phoneNumber: digits }));
        }}
      />

      <SectionHeader title="Adres" />
      {field('address', 'Adres', { multiline: true })}
      {field('city', 'Şehir')}
      {field('region', 'İlçe')}
      {field('notes', 'Müşterilere not', { multiline: true, placeholder: 'örn. Otopark mevcuttur' })}

      <SectionHeader title="Haritadaki konum" />
      <Card style={{ padding: 0, overflow: 'hidden', marginBottom: Spacing.lg }}>
        <View style={{ height: 240 }}>
          <AppMap center={mapCenter} radiusKm={coords ? 0.8 : 8} pin={coords} onPick={setCoords} />
        </View>
        <View style={{ padding: Spacing.lg, gap: Spacing.md }}>
          <Row style={{ alignItems: 'flex-start' }}>
            <Ionicons name={coords ? 'checkmark-circle' : 'alert-circle-outline'} size={18} color={coords ? c.success : c.warning} />
            <View style={{ flex: 1 }}>
              <AppText style={{ fontWeight: '600' }}>{coords ? 'Konum seçildi' : 'Konum seçilmedi'}</AppText>
              <AppText variant="caption">
                {coords
                  ? `${coords.latitude.toFixed(5)}, ${coords.longitude.toFixed(5)} · iğneyi taşımak için haritaya dokunun`
                  : 'Müşterilerin sizi haritada görebilmesi için haritaya dokunun ya da aşağıdaki seçenekleri kullanın.'}
              </AppText>
            </View>
          </Row>
          <Row style={{ flexWrap: 'wrap' }}>
            <Button size="sm" variant="secondary" icon="locate" title="Mevcut konumum" loading={locating === 'gps'} onPress={useCurrentLocation} />
            {Platform.OS !== 'web' ? (
              <Button size="sm" variant="secondary" icon="search" title="Adresten bul" loading={locating === 'address'} onPress={findFromAddress} />
            ) : null}
            {coords ? <Button size="sm" variant="danger" icon="trash-outline" title="Kaldır" onPress={() => setCoords(null)} /> : null}
          </Row>
        </View>
      </Card>
    </Screen>
  );
}
