import { router, useLocalSearchParams } from 'expo-router';
import { Lock, Mail, Store, User, Users } from 'lucide-react-native';
import { useState } from 'react';
import { KeyboardAvoidingView, Platform, StyleSheet, View } from 'react-native';

import { api, type Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, CodeField, ErrorBanner, Screen, ScreenHeader, Segmented, TextField } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';

type Step = 'request' | 'code' | 'password';

const TITLE: Record<Step, string> = { request: 'Şifremi unuttum', code: 'Kodu girin', password: 'Yeni şifre' };

/**
 * Şifremi unuttum: 1) e-postaya 6 haneli kod istenir, 2) kod girilir, 3) yeni şifre belirlenir.
 * Kodu API yalnızca yeni şifreyle birlikte doğrular; yanlış kod hatası son adımda görünür.
 * Başarılı olunca oturum açılır ve (auth) yerleşimi ana ekrana yönlendirir.
 */
export default function ForgotPasswordScreen() {
  const { colors } = useTheme();
  const { resetPassword } = useAuth();
  const params = useLocalSearchParams<{ role?: string; email?: string }>();
  const [role, setRole] = useState<Role>(params.role === 'Business' || params.role === 'Employee' ? params.role : 'Customer');
  const [email, setEmail] = useState(params.email ?? '');
  const [step, setStep] = useState<Step>('request');
  const [code, setCode] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [info, setInfo] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  async function requestCode() {
    if (!email.trim()) return setError('E-posta adresinizi giriniz.');
    setLoading(true);
    setError(null);
    try {
      await api.auth.forgotPassword(email.trim(), role);
      setInfo(`${email.trim()} adresi kayıtlıysa 6 haneli bir kod gönderdik. Kod 15 dakika geçerlidir.`);
      setCode('');
      setStep('code');
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setLoading(false);
    }
  }

  function confirmCode() {
    if (code.trim().length !== 6) return setError('E-postadaki 6 haneli kodu giriniz.');
    setError(null);
    setStep('password');
  }

  async function submit() {
    if (password.length < 6) return setError('Şifre en az 6 karakter olmalıdır.');
    setLoading(true);
    setError(null);
    try {
      await resetPassword(email, role, code, password);
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setLoading(false);
    }
  }

  function back() {
    if (step === 'password') {
      setStep('code');
      setError(null);
    } else if (step === 'code') {
      setStep('request');
      setError(null);
      setInfo(null);
      setCode('');
    } else if (router.canGoBack()) router.back();
    else router.replace('/login');
  }

  return (
    <KeyboardAvoidingView style={[styles.fill, { backgroundColor: colors.bg }]} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
      <Screen edges={['top', 'bottom']}>
        <ScreenHeader
          title={TITLE[step]}
          subtitle={
            step === 'request'
              ? 'Hesabınızın e-posta adresini girin; şifrenizi sıfırlamanız için bir doğrulama kodu gönderelim.'
              : step === 'code'
                ? (info ?? undefined)
                : 'Yeni şifrenizi belirleyin; ardından oturumunuz açılır.'
          }
          onBack={back}
        />
        <View style={styles.content}>
          {error ? <ErrorBanner message={error} /> : null}

          {step === 'request' ? (
            <>
              <Segmented
                value={role}
                onChange={setRole}
                options={[
                  { value: 'Customer', label: 'Müşteri', icon: User },
                  { value: 'Business', label: 'İşletme', icon: Store },
                  { value: 'Employee', label: 'Çalışan', icon: Users },
                ]}
              />
              <TextField
                label="E-posta"
                icon={Mail}
                value={email}
                onChangeText={setEmail}
                autoCapitalize="none"
                autoComplete="email"
                keyboardType="email-address"
                placeholder="ornek@mail.com"
                onSubmitEditing={requestCode}
              />
              <Button title="Kod gönder" onPress={requestCode} loading={loading} />
            </>
          ) : step === 'code' ? (
            <>
              <CodeField label="Doğrulama kodu" value={code} onChange={setCode} autoFocus />
              <Button title="Devam et" onPress={confirmCode} />
              <Button title="Kodu tekrar gönder" variant="ghost" onPress={back} />
              <AppText variant="caption" color={colors.textMuted} style={styles.center}>
                Kod gelmediyse spam klasörünü kontrol edin. Yeni kod en erken 1 dakika sonra gönderilir.
              </AppText>
            </>
          ) : (
            <>
              <TextField
                label="Yeni şifre"
                icon={Lock}
                value={password}
                onChangeText={setPassword}
                secureTextEntry
                autoComplete="new-password"
                placeholder="En az 6 karakter"
                autoFocus
                onSubmitEditing={submit}
              />
              <Button title="Şifreyi güncelle" onPress={submit} loading={loading} />
              <Button title="Kodu değiştir" variant="ghost" onPress={back} />
            </>
          )}
        </View>
      </Screen>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.md },
  center: { textAlign: 'center' },
});
