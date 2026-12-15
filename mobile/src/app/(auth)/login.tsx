import { Ionicons } from '@expo/vector-icons';
import { LinearGradient } from 'expo-linear-gradient';
import { Link } from 'expo-router';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, ScrollView, StyleSheet, Text, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import type { Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { SocialButtons } from '@/components/social-buttons';
import { AppText, Button, ErrorBanner, Segmented, TextField } from '@/components/ui';
import { MaxContentWidth, Radius, Spacing } from '@/constants/theme';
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
    <KeyboardAvoidingView style={{ flex: 1, backgroundColor: c.background }} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <ScrollView contentContainerStyle={{ flexGrow: 1 }} keyboardShouldPersistTaps="handled" showsVerticalScrollIndicator={false}>
        <LinearGradient colors={[c.heroFrom, c.heroTo]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.hero}>
          <View style={[styles.bubble, { top: -60, right: -40, width: 220, height: 220 }]} />
          <View style={[styles.bubble, { bottom: 10, left: -50, width: 150, height: 150 }]} />
          <SafeAreaView edges={['top']} style={{ alignItems: 'center' }}>
            <View style={styles.logo}>
              <Ionicons name="calendar" size={34} color="#FFFFFF" />
            </View>
            <Text style={styles.brand}>Randevu</Text>
            <Text style={styles.tagline}>Kuaförden kliniğe, randevunuz saniyeler içinde hazır.</Text>
          </SafeAreaView>
        </LinearGradient>

        <View style={styles.body}>
          <View style={[styles.card, { backgroundColor: c.card, borderColor: c.border, boxShadow: `0 12px 32px ${c.shadow}` }]}>
            <AppText variant="heading" style={{ fontSize: 20 }}>
              Tekrar hoş geldiniz
            </AppText>
            <AppText variant="caption" style={{ marginTop: 2, marginBottom: Spacing.lg }}>
              Hesabınıza giriş yapın
            </AppText>

            <Segmented
              value={role}
              onChange={setRole}
              options={[
                { value: 'Customer', label: 'Müşteri', icon: 'person-outline' },
                { value: 'Business', label: 'İşletme', icon: 'storefront-outline' },
              ]}
            />
            <View style={{ height: Spacing.lg }} />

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

            <Button title="Giriş yap" icon="log-in-outline" onPress={submit} loading={loading} style={{ marginTop: Spacing.xs }} />

            <SocialButtons role={role} verb="giriş yap" />
          </View>

          <View style={{ alignItems: 'center', marginVertical: Spacing.xl }}>
            <Link href={{ pathname: '/register', params: { role } }}>
              <AppText variant="caption">
                Hesabınız yok mu?{' '}
                <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>
                  Kayıt olun
                </AppText>
              </AppText>
            </Link>
          </View>
        </View>
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  hero: { paddingHorizontal: Spacing.xl, paddingBottom: 72, overflow: 'hidden' },
  bubble: { position: 'absolute', borderRadius: 999, backgroundColor: 'rgba(255,255,255,0.09)' },
  logo: {
    width: 68,
    height: 68,
    borderRadius: 22,
    backgroundColor: 'rgba(255,255,255,0.2)',
    borderWidth: 1,
    borderColor: 'rgba(255,255,255,0.35)',
    alignItems: 'center',
    justifyContent: 'center',
    marginTop: Spacing.xxl,
    marginBottom: Spacing.md,
  },
  brand: { color: '#FFFFFF', fontSize: 30, fontWeight: '800', letterSpacing: -0.5 },
  tagline: { color: 'rgba(255,255,255,0.85)', fontSize: 15, textAlign: 'center', marginTop: 6, maxWidth: 300 },
  body: { paddingHorizontal: Spacing.lg, marginTop: -48, width: '100%', maxWidth: MaxContentWidth, alignSelf: 'center' },
  card: { borderRadius: Radius.xl, borderWidth: StyleSheet.hairlineWidth, padding: Spacing.xl },
});
