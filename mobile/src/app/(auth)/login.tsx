import { Ionicons } from '@expo/vector-icons';
import { Link } from 'expo-router';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, View } from 'react-native';

import type { Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, ErrorBanner, Screen, Segmented, TextField } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';

export default function LoginScreen() {
  const c = useTheme();
  const { login } = useAuth();
  const [role, setRole] = useState<Role>('Customer');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  async function submit() {
    if (!email || !password) {
      setError('E-posta ve şifre giriniz.');
      return;
    }
    setLoading(true);
    setError(null);
    try {
      await login(email, password, role);
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setLoading(false);
    }
  }

  return (
    <KeyboardAvoidingView style={{ flex: 1 }} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen edges={['top', 'bottom']} contentStyle={{ justifyContent: 'center' }}>
        <View style={{ alignItems: 'center', marginBottom: Spacing.xxl }}>
          <View
            style={{
              width: 72,
              height: 72,
              borderRadius: Radius.lg,
              backgroundColor: c.primary,
              alignItems: 'center',
              justifyContent: 'center',
              marginBottom: Spacing.lg,
            }}>
            <Ionicons name="calendar" size={36} color={c.onPrimary} />
          </View>
          <AppText variant="title">Randevu</AppText>
          <AppText variant="caption" style={{ marginTop: 4 }}>
            Hesabınıza giriş yapın
          </AppText>
        </View>

        <Segmented
          value={role}
          onChange={setRole}
          options={[
            { value: 'Customer', label: 'Müşteri' },
            { value: 'Business', label: 'İşletme' },
          ]}
        />
        <View style={{ height: Spacing.xl }} />

        {error ? <ErrorBanner message={error} /> : null}

        <TextField
          label="E-posta"
          icon="mail-outline"
          value={email}
          onChangeText={setEmail}
          autoCapitalize="none"
          autoComplete="email"
          keyboardType="email-address"
          placeholder="ornek@mail.com"
        />
        <TextField
          label="Şifre"
          icon="lock-closed-outline"
          value={password}
          onChangeText={setPassword}
          secureTextEntry
          autoComplete="password"
          placeholder="••••••"
          onSubmitEditing={submit}
        />

        <Button title="Giriş yap" onPress={submit} loading={loading} style={{ marginTop: Spacing.sm }} />

        <View style={{ alignItems: 'center', marginTop: Spacing.xl }}>
          <Link href={{ pathname: '/register', params: { role } }}>
            <AppText variant="caption">
              Hesabınız yok mu? <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>Kayıt olun</AppText>
            </AppText>
          </Link>
        </View>
      </Screen>
    </KeyboardAvoidingView>
  );
}
