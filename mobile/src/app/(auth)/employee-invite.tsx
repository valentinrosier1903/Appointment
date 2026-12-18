import { router } from 'expo-router';
import { KeyRound, Lock, Mail } from 'lucide-react-native';
import { useState } from 'react';

import { useAuth } from '@/auth/auth-context';
import { FormScreen, InfoNote, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';

const back = () => (router.canGoBack() ? router.back() : router.replace('/login'));

/** Çalışan, işletmesinden aldığı davet koduyla kendi giriş bilgilerini belirler. Başarılı olunca oturum açılır. */
export default function EmployeeInviteScreen() {
  const { activateEmployee } = useAuth();
  const [form, setForm] = useState({ code: '', email: '', password: '' });
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const set = (key: keyof typeof form) => (value: string) => setForm((f) => ({ ...f, [key]: value }));

  async function save() {
    if (form.code.replace(/[^a-z0-9]/gi, '').length !== 8) return setError('Davet kodu 8 karakterdir. Kodu eksiksiz giriniz.');
    if (!form.email.trim()) return setError('E-posta adresinizi giriniz.');
    if (form.password.length < 6) return setError('Şifre en az 6 karakter olmalıdır.');
    setSaving(true);
    setError(null);
    try {
      await activateEmployee(form.code, form.email.trim(), form.password);
    } catch (e) {
      setError(errorMessage(e));
      setSaving(false);
    }
  }

  return (
    <FormScreen title="Davet kodum var" submitTitle="Hesabımı oluştur" onSubmit={save} saving={saving} error={error} onBack={back}>
      <InfoNote>İşletmenizin gönderdiği kodu yazın, kendi e-postanızı ve şifrenizi belirleyin. Sonraki girişlerde bunları kullanırsınız.</InfoNote>
      <TextField label="Davet kodu" icon={KeyRound} value={form.code} onChangeText={set('code')} placeholder="ABCD-2345" autoCapitalize="characters" autoCorrect={false} maxLength={12} />
      <TextField label="E-posta" icon={Mail} value={form.email} onChangeText={set('email')} placeholder="ornek@mail.com" autoCapitalize="none" autoComplete="email" keyboardType="email-address" />
      <TextField label="Şifre" icon={Lock} value={form.password} onChangeText={set('password')} placeholder="En az 6 karakter" secureTextEntry autoComplete="new-password" onSubmitEditing={save} />
    </FormScreen>
  );
}
