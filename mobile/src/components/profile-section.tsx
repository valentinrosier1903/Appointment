import { useState } from 'react';
import { View } from 'react-native';

import { api } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { errorMessage } from '@/hooks/use-api';
import { Spacing } from '@/constants/theme';
import { Button, Card, confirm, ListItem, notify, SectionHeader, TextField } from './ui';

/** Şifre değiştirme ve çıkış — her iki rolde ortak. */
export function AccountSection() {
  const { logout } = useAuth();
  const [open, setOpen] = useState(false);
  const [current, setCurrent] = useState('');
  const [next, setNext] = useState('');
  const [saving, setSaving] = useState(false);

  async function changePassword() {
    if (next.length < 6) {
      notify('Şifre en az 6 karakter olmalıdır.');
      return;
    }
    setSaving(true);
    try {
      await api.auth.changePassword(current, next);
      notify('Şifreniz güncellendi.');
      setOpen(false);
      setCurrent('');
      setNext('');
    } catch (e) {
      notify('Şifre değiştirilemedi', errorMessage(e));
    } finally {
      setSaving(false);
    }
  }

  return (
    <View style={{ marginBottom: Spacing.xl }}>
      <SectionHeader title="Hesap" />
      <Card style={{ paddingVertical: 0 }}>
        <ListItem icon="key-outline" title="Şifre değiştir" onPress={() => setOpen((o) => !o)} />
        {open ? (
          <View style={{ paddingVertical: Spacing.md }}>
            <TextField label="Mevcut şifre" secureTextEntry value={current} onChangeText={setCurrent} />
            <TextField label="Yeni şifre" secureTextEntry value={next} onChangeText={setNext} />
            <Button title="Kaydet" onPress={changePassword} loading={saving} />
          </View>
        ) : null}
        <ListItem
          icon="log-out-outline"
          title="Çıkış yap"
          danger
          onPress={async () => {
            if (await confirm('Çıkış', 'Hesabınızdan çıkış yapılsın mı?', 'Çıkış yap', true)) await logout();
          }}
          right={<View />}
        />
      </Card>
    </View>
  );
}
