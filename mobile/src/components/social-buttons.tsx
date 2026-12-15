import { Ionicons } from '@expo/vector-icons';
import * as Facebook from 'expo-auth-session/providers/facebook';
import Constants, { ExecutionEnvironment } from 'expo-constants';
import * as WebBrowser from 'expo-web-browser';
import { useEffect, useState } from 'react';
import { ActivityIndicator, Pressable, StyleSheet, Text, View } from 'react-native';

import { api, type ExternalProvider, type ExternalProviderInfo, type Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { getGoogleIdToken, type SocialTokenResult } from '@/auth/google-sign-in';
import { Radius, Spacing } from '@/constants/theme';
import { FACEBOOK_APP_ID } from '@/constants/social';
import { errorMessage } from '@/hooks/use-api';
import { useAppTheme } from '@/theme/theme-context';
import { AppText, notify } from './ui';

// Web'de giriş penceresi (popup) kapanırken sonucu ana pencereye iletir.
WebBrowser.maybeCompleteAuthSession();

const PROVIDERS: { id: ExternalProvider; icon: 'logo-google' | 'logo-facebook' }[] = [
  { id: 'Google', icon: 'logo-google' },
  { id: 'Facebook', icon: 'logo-facebook' },
];

const isExpoGo = Constants.executionEnvironment === ExecutionEnvironment.StoreClient;

/**
 * Google / Facebook ile giriş.
 * Akış: sağlayıcıdan token alınır (Google: id_token, Facebook: access_token) → POST /api/auth/external
 * → API token'ı doğrular ve kendi oturum token'ını döner. `role` hangi hesap türüyle girileceğini belirler.
 */
export function SocialButtons({ role, verb = 'giriş yap' }: { role: Role; verb?: string }) {
  const { colors: c, scheme } = useAppTheme();
  const { externalLogin } = useAuth();
  const [providers, setProviders] = useState<ExternalProviderInfo[] | null>(null);
  const [busy, setBusy] = useState<ExternalProvider | null>(null);
  const [, , promptFacebook] = Facebook.useAuthRequest({ clientId: FACEBOOK_APP_ID });

  useEffect(() => {
    api.auth.externalProviders().then(setProviders).catch(() => setProviders([]));
  }, []);

  async function getFacebookToken(): Promise<SocialTokenResult> {
    if (isExpoGo)
      return { status: 'unavailable', message: 'Facebook ile giriş Expo Go içinde çalışmaz; uygulamanın geliştirme derlemesi (development build) gerekir.' };
    const result = await promptFacebook();
    if (result.type === 'success') {
      const token = result.authentication?.accessToken ?? result.params.access_token;
      return token ? { status: 'success', token } : { status: 'unavailable', message: 'Facebook kimlik bilgisi alınamadı.' };
    }
    if (result.type === 'error') return { status: 'unavailable', message: result.error?.message ?? 'Facebook ile giriş başarısız oldu.' };
    return { status: 'cancelled' };
  }

  async function press(id: ExternalProvider) {
    if (busy) return;
    if (providers && !providers.find((p) => p.provider === id)?.enabled) {
      notify(`${id} ile giriş kapalı`, 'Bu giriş yöntemi sunucuda etkinleştirilmemiş. E-posta ve şifrenizle devam edebilirsiniz.');
      return;
    }
    setBusy(id);
    try {
      const result = id === 'Google' ? await getGoogleIdToken() : await getFacebookToken();
      if (result.status === 'unavailable') notify(`${id} ile giriş`, result.message);
      // Başarılıysa oturum açılır ve kök yönlendirme ana ekrana götürür.
      if (result.status === 'success') await externalLogin(id, result.token, role);
    } catch (e) {
      notify(`${id} ile giriş yapılamadı`, errorMessage(e));
    } finally {
      setBusy(null);
    }
  }

  const brand = {
    Google: { bg: scheme === 'dark' ? c.elevated : '#FFFFFF', fg: c.text, border: c.border, icon: '#EA4335' },
    Facebook: { bg: '#1877F2', fg: '#FFFFFF', border: '#1877F2', icon: '#FFFFFF' },
  } as const;

  return (
    <View>
      <View style={styles.divider}>
        <View style={[styles.line, { backgroundColor: c.border }]} />
        <AppText variant="caption" color={c.textMuted} style={{ fontWeight: '600' }}>
          veya şununla {verb}
        </AppText>
        <View style={[styles.line, { backgroundColor: c.border }]} />
      </View>
      <View style={styles.row}>
        {PROVIDERS.map((p) => {
          const b = brand[p.id];
          return (
            <Pressable
              key={p.id}
              onPress={() => press(p.id)}
              disabled={!!busy}
              accessibilityRole="button"
              accessibilityLabel={`${p.id} ile ${verb}`}
              style={({ pressed }) => [styles.button, { backgroundColor: b.bg, borderColor: b.border }, (pressed || (busy && busy !== p.id)) && { opacity: 0.6 }]}>
              {busy === p.id ? <ActivityIndicator color={b.fg} /> : <Ionicons name={p.icon} size={19} color={b.icon} />}
              <Text style={{ color: b.fg, fontWeight: '700', fontSize: 15 }}>{p.id}</Text>
            </Pressable>
          );
        })}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  divider: { flexDirection: 'row', alignItems: 'center', gap: Spacing.md, marginVertical: Spacing.lg },
  line: { flex: 1, height: StyleSheet.hairlineWidth },
  row: { flexDirection: 'row', gap: Spacing.md },
  button: { flex: 1, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 8, minHeight: 50, borderRadius: Radius.md, borderWidth: 1 },
});
