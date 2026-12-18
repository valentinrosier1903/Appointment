import { router, useLocalSearchParams } from 'expo-router';
import { Mail, Trash2, User } from 'lucide-react-native';
import { useEffect, useState } from 'react';

import { api, type SaveBusinessCustomerRequest } from '@/api';
import { Button, confirm, FormScreen, PhoneField, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { countryByDial, DEFAULT_COUNTRY, isCompletePhone, type Country } from '@/utils/phone';

/** Müşteri ekleme; `id` verilirse işletmenin eklediği kaydı düzenler. */
export function CustomerForm({ onAdd = api.myBusiness.addCustomer }: { onAdd?: (body: SaveBusinessCustomerRequest) => Promise<unknown> }) {
  const params = useLocalSearchParams<{ id?: string }>();
  const id = params.id ? Number(params.id) : null;
  const [form, setForm] = useState({ name: '', mobileNo: '', email: '', notes: '' });
  const [country, setCountry] = useState<Country>(DEFAULT_COUNTRY);
  /** Kayıtlı numara: şablona uymayan yabancı numaralar değiştirilmeden kaydedilebilsin diye. */
  const [savedPhone, setSavedPhone] = useState<string | null>(null);
  const [loading, setLoading] = useState(id !== null);
  const [ready, setReady] = useState(id === null);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (id === null) return;
    api.myBusiness
      .customers()
      .then((list) => {
        const c = list.find((x) => x.recordNo === id);
        if (!c) return setError('Müşteri kaydı bulunamadı.');
        setForm({ name: c.name, mobileNo: c.mobileNo, email: c.email ?? '', notes: c.notes ?? '' });
        setCountry(countryByDial(c.phoneCountryCode));
        setSavedPhone(`${c.phoneCountryCode}${c.mobileNo}`);
        setReady(true);
      })
      .catch((e) => setError(errorMessage(e)))
      .finally(() => setLoading(false));
  }, [id]);

  const set = (key: keyof typeof form) => (value: string) => setForm((f) => ({ ...f, [key]: value }));

  async function run(action: () => Promise<unknown>) {
    setSaving(true);
    setError(null);
    try {
      await action();
      router.back();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  function save() {
    if (!form.name.trim()) return setError('Ad soyad zorunludur.');
    if (`${country.dial}${form.mobileNo}` !== savedPhone && !isCompletePhone(form.mobileNo, country)) return setError('Telefon numarasını eksiksiz giriniz.');
    const body = {
      name: form.name.trim(),
      phoneCountryCode: country.dial,
      mobileNo: form.mobileNo,
      email: form.email.trim() || undefined,
      notes: form.notes.trim() || undefined,
    };
    void run(() => (id === null ? onAdd(body) : api.myBusiness.updateCustomer(id, body)));
  }

  async function remove() {
    if (id === null) return;
    if (await confirm('Müşteriyi sil', `${form.name} müşterilerinizden silinsin mi? Geçmiş randevuları etkilenmez.`, 'Sil', true))
      void run(() => api.myBusiness.deleteCustomer(id));
  }

  return (
    <FormScreen
      title={id === null ? 'Müşteri ekle' : 'Müşteriyi düzenle'}
      submitTitle={id === null ? 'Müşteriyi ekle' : 'Kaydet'}
      onSubmit={save}
      saving={saving}
      loading={loading}
      ready={ready}
      error={error}>
      <TextField label="Ad soyad" icon={User} value={form.name} onChangeText={set('name')} autoFocus={id === null} autoCapitalize="words" maxLength={200} />
      <PhoneField
        country={country}
        value={form.mobileNo}
        onChange={(digits, next) => {
          setCountry(next);
          set('mobileNo')(digits);
        }}
      />
      <TextField
        label="E-posta"
        icon={Mail}
        value={form.email}
        onChangeText={set('email')}
        placeholder="İsteğe bağlı"
        autoCapitalize="none"
        keyboardType="email-address"
        maxLength={200}
      />
      <TextField label="Not" value={form.notes} onChangeText={set('notes')} placeholder="İsteğe bağlı, müşteri görmez" multiline maxLength={1000} />
      {id !== null ? <Button variant="danger" icon={Trash2} title="Müşteriyi sil" disabled={saving} onPress={() => void remove()} /> : null}
    </FormScreen>
  );
}
