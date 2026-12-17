import { Redirect } from 'expo-router';
import { Lock } from 'lucide-react-native';
import { useState } from 'react';

import { api } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { FormScreen, notify, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { goBack } from '@/utils/links';

/** Her iki rolde ortak olduğu için rol gruplarının dışında durur. */
export default function ChangePasswordScreen() {
  const { user } = useAuth();
  const [current, setCurrent] = useState('');
  const [next, setNext] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  if (!user) return <Redirect href="/login" />;

  async function save() {
    if (next.length < 6) return setError('Şifre en az 6 karakter olmalıdır.');
    setSaving(true);
    setError(null);
    try {
      await api.auth.changePassword(current, next);
      notify('Şifreniz güncellendi.');
      goBack();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  return (
    <FormScreen title="Şifre değiştir" submitTitle="Şifreyi güncelle" onSubmit={save} saving={saving} error={error}>
      <TextField label="Mevcut şifre" icon={Lock} secureTextEntry autoComplete="current-password" value={current} onChangeText={setCurrent} />
      <TextField label="Yeni şifre" icon={Lock} secureTextEntry autoComplete="new-password" value={next} onChangeText={setNext} placeholder="En az 6 karakter" onSubmitEditing={save} />
    </FormScreen>
  );
}
