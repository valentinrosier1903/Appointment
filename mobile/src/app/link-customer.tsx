import { Redirect } from 'expo-router';
import { Lock } from 'lucide-react-native';
import { useState } from 'react';

import { useAuth } from '@/auth/auth-context';
import { FormScreen, InfoNote, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { goBack } from '@/utils/links';

/** İşletmeyle aynı e-postayla ayrı açılmış müşteri hesabını bağlar; sonrasında iki mod arasında şifresiz geçilir. */
export default function LinkCustomerScreen() {
  const { user, linkCustomer } = useAuth();
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  if (!user) return <Redirect href="/login" />;

  async function save() {
    if (!password) return setError('Müşteri hesabınızın şifresini girin.');
    setSaving(true);
    setError(null);
    try {
      await linkCustomer(password);
      // Altta kalan ekran yeni role göre kendisi yönlenir.
      goBack();
    } catch (e) {
      setError(errorMessage(e));
      setSaving(false);
    }
  }

  return (
    <FormScreen title="Hesaplarınızı bağlayın" subtitle={user.email} submitTitle="Bağla ve müşteri moduna geç" onSubmit={save} saving={saving} error={error}>
      <InfoNote>Bu e-postayla ayrı bir müşteri hesabınız var. Müşteri hesabının şifresini bir kez girin; sonrasında iki mod arasında şifresiz geçersiniz.</InfoNote>
      <TextField label="Müşteri hesabının şifresi" icon={Lock} secureTextEntry autoComplete="current-password" value={password} onChangeText={setPassword} onSubmitEditing={save} />
      <InfoNote>Şifreyi hatırlamıyorsanız çıkış yapıp giriş ekranında Müşteri seçiliyken şifrenizi sıfırlayın.</InfoNote>
    </FormScreen>
  );
}
