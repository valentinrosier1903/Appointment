import * as Facebook from 'expo-auth-session/providers/facebook';
import Constants, { ExecutionEnvironment } from 'expo-constants';
import * as WebBrowser from 'expo-web-browser';
import { useEffect, useState } from 'react';
import { ActivityIndicator, Platform, Pressable, StyleSheet, View } from 'react-native';

import { api, type ExternalProvider, type ExternalProviderInfo, type Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { getGoogleIdToken, type SocialTokenResult } from '@/auth/google-sign-in';
import { FacebookLogo, GoogleLogo } from '@/components/brand-logos';
import { AppText, notify } from '@/components/ui';
import { FACEBOOK_APP_ID } from '@/constants/social';
import { errorMessage } from '@/hooks/use-api';
import { radius, size, spacing, useTheme } from '@/theme';

// Web'de giriş penceresi (popup) kapanırken sonucu ana pencereye iletir.
WebBrowser.maybeCompleteAuthSession();

const PROVIDERS: { id: ExternalProvider; Logo: typeof GoogleLogo }[] = [
  { id: 'Google', Logo: GoogleLogo },
  { id: 'Facebook', Logo: FacebookLogo },
];

const isExpoGo = Constants.executionEnvironment === ExecutionEnvironment.StoreClient;

/**
 * Tarayıcı, https ya da localhost olmayan adreslerde (ör. http://192.168.1.53:8081) WebCrypto'yu kapatır.
 * Facebook isteği daha ekran açılırken hazırlanır ve PKCE ile nonce üretimi orada hata verir. O adreslerde
 * ikisi de üretilmez; bu istek hiç gönderilmez, düğmeye basılınca giriş yerine açıklama gösterilir.
 */
const isInsecureWeb = Platform.OS === 'web' && !globalThis.crypto?.subtle;
const FACEBOOK_REQUEST = isInsecureWeb
  ? { clientId: FACEBOOK_APP_ID, usePKCE: false, extraParams: { nonce: 'kullanilmiyor' } }
  : { clientId: FACEBOOK_APP_ID };

/**
 * Google / Facebook ile giriş.
 * Akış: sağlayıcıdan token alınır (Google: id_token, Facebook: access_token) → POST /api/auth/external
 * → API token'ı doğrular ve kendi oturum token'ını döner. `role` hangi hesap türüyle girileceğini belirler.
 */
export function SocialButtons({ role, verb = 'giriş yap' }: { role: Role; verb?: string }) {
  const { colors } = useTheme();
  const { externalLogin } = useAuth();
  const [providers, setProviders] = useState<ExternalProviderInfo[] | null>(null);
  const [busy, setBusy] = useState<ExternalProvider | null>(null);
  const [, , promptFacebook] = Facebook.useAuthRequest(FACEBOOK_REQUEST);

  useEffect(() => {
    api.auth.externalProviders().then(setProviders).catch(() => setProviders([]));
  }, []);

  async function getFacebookToken(): Promise<SocialTokenResult> {
    if (isExpoGo)
      return { status: 'unavailable', message: 'Facebook ile giriş Expo Go içinde çalışmaz; uygulamanın geliştirme derlemesi (development build) gerekir.' };
    if (isInsecureWeb)
      return { status: 'unavailable', message: 'Facebook ile giriş yalnızca güvenli (https) adreste çalışır. E-posta ve şifrenizle devam edebilirsiniz.' };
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

  return (
    <View style={styles.container}>
      <View style={styles.divider}>
        <View style={[styles.line, { backgroundColor: colors.border }]} />
        <AppText variant="caption" color={colors.textMuted}>
          veya
        </AppText>
        <View style={[styles.line, { backgroundColor: colors.border }]} />
      </View>
      <View style={styles.row}>
        {PROVIDERS.map(({ id, Logo }) => (
          <Pressable
            key={id}
            onPress={() => press(id)}
            disabled={!!busy}
            accessibilityRole="button"
            accessibilityLabel={`${id} ile ${verb}`}
            accessibilityState={{ disabled: !!busy, busy: busy === id }}
            style={({ pressed }) => [
              styles.button,
              { backgroundColor: colors.surface, borderColor: colors.border },
              (pressed || (busy && busy !== id)) && { opacity: 0.6 },
            ]}>
            {busy === id ? <ActivityIndicator color={colors.text} /> : <Logo />}
            <AppText variant="cardTitle">{id}</AppText>
          </Pressable>
        ))}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  container: { gap: spacing.md },
  divider: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  line: { flex: 1, height: 1 },
  row: { flexDirection: 'row', gap: spacing.sm },
  button: { flex: 1, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: spacing.xs, minHeight: size.button, borderRadius: radius.input, borderWidth: 1 },
});
