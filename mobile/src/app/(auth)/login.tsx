import { Link } from 'expo-router';
import { CalendarCheck, Lock, Mail, Store, User, Users } from 'lucide-react-native';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, StyleSheet, View } from 'react-native';

import type { Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { SocialButtons } from '@/components/social-buttons';
import { AppText, Button, ErrorBanner, Icon, Screen, Segmented, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';

export default function LoginScreen() {
  const { colors } = useTheme();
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
    <KeyboardAvoidingView style={[styles.fill, { backgroundColor: colors.bg }]} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen edges={['top', 'bottom']} contentStyle={styles.content}>
        <View style={styles.brand}>
          <View style={[styles.logo, { backgroundColor: colors.accent }]}>
            <Icon icon={CalendarCheck} size={22} color={colors.onAccent} />
          </View>
          <AppText variant="section">Randevu</AppText>
        </View>

        <View style={styles.heading}>
          <AppText variant="display" accessibilityRole="header">
            Tekrar hoş geldiniz
          </AppText>
          <AppText color={colors.textMuted}>Randevularınızı yönetmek için giriş yapın.</AppText>
        </View>

        <Segmented
          value={role}
          onChange={setRole}
          options={[
            { value: 'Customer', label: 'Müşteri', icon: User },
            { value: 'Business', label: 'İşletme', icon: Store },
            { value: 'Employee', label: 'Çalışan', icon: Users },
          ]}
        />

        {error ? <ErrorBanner message={error} /> : null}

        <TextField
          label="E-posta"
          icon={Mail}
          value={email}
          onChangeText={setEmail}
          autoCapitalize="none"
          autoComplete="email"
          keyboardType="email-address"
          placeholder="ornek@mail.com"
        />
        <TextField
          label="Şifre"
          icon={Lock}
          value={password}
          onChangeText={setPassword}
          secureTextEntry
          autoComplete="password"
          placeholder="••••••"
          onSubmitEditing={submit}
        />

        <Link href={{ pathname: '/forgot-password', params: { role, email: email.trim() } }} style={styles.forgot}>
          <AppText variant="buttonSm" color={colors.accent}>
            Şifremi unuttum
          </AppText>
        </Link>

        <Button title="Giriş yap" onPress={submit} loading={loading} />

        {role === 'Employee' ? (
          <Link href="/employee-invite" style={styles.register}>
            <AppText color={colors.textMuted}>
              İlk girişiniz mi?{' '}
              <AppText variant="cardTitle" color={colors.accent}>
                Davet kodum var
              </AppText>
            </AppText>
          </Link>
        ) : (
          <>
            <SocialButtons role={role} verb="giriş yap" />

            <Link href={{ pathname: '/register', params: { role } }} style={styles.register}>
              <AppText color={colors.textMuted}>
                Hesabınız yok mu?{' '}
                <AppText variant="cardTitle" color={colors.accent}>
                  Kayıt olun
                </AppText>
              </AppText>
            </Link>
          </>
        )}
      </Screen>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.md, paddingTop: spacing.lg },
  brand: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  logo: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
  heading: { gap: 6, marginTop: spacing.md, marginBottom: spacing.xxs },
  // Dikey iç boşluk dokunma alanını 44 px'e çıkarır.
  forgot: { alignSelf: 'flex-end', paddingVertical: spacing.sm, marginVertical: -spacing.sm },
  register: { alignSelf: 'center', paddingVertical: spacing.sm },
});
