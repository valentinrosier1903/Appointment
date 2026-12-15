import { Ionicons } from '@expo/vector-icons';
import { useEffect, useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';

import { api, type ExternalProvider, type ExternalProviderInfo } from '@/api';
import { Radius, Spacing } from '@/constants/theme';
import { useAppTheme } from '@/theme/theme-context';
import { AppText, notify } from './ui';

const PROVIDERS: { id: ExternalProvider; label: string; icon: 'logo-google' | 'logo-facebook' | 'logo-apple' }[] = [
  { id: 'Google', label: 'Google', icon: 'logo-google' },
  { id: 'Facebook', label: 'Facebook', icon: 'logo-facebook' },
  { id: 'Apple', label: 'Apple', icon: 'logo-apple' },
];

/**
 * Google / Facebook / Apple ile giriş butonları.
 * Sağlayıcı anahtarları API'de (ExternalAuth ayarları) tanımlanana kadar butonlar görseldir:
 * /api/auth/external/providers hepsini enabled=false döner ve basınca bilgi mesajı gösterilir.
 */
export function SocialButtons({ verb = 'giriş yap' }: { verb?: string }) {
  const { colors: c, scheme } = useAppTheme();
  const [providers, setProviders] = useState<ExternalProviderInfo[]>([]);

  useEffect(() => {
    api.auth.externalProviders().then(setProviders).catch(() => undefined);
  }, []);

  function press(id: ExternalProvider) {
    const enabled = providers.find((p) => p.provider === id)?.enabled;
    if (!enabled) {
      notify(`${id} ile giriş yakında`, 'Bu giriş yöntemi henüz etkinleştirilmedi. Şimdilik e-posta ve şifrenizle devam edebilirsiniz.');
      return;
    }
    // Anahtarlar tanımlandığında: sağlayıcının SDK'sından alınan token
    // api.auth.externalLogin(id, token, role) ile API'ye gönderilecek.
    notify(`${id} ile giriş`, 'Uygulama tarafındaki bağlantı henüz tamamlanmadı.');
  }

  const brand = {
    Google: { bg: scheme === 'dark' ? c.elevated : '#FFFFFF', fg: c.text, border: c.border, icon: '#EA4335' },
    Facebook: { bg: '#1877F2', fg: '#FFFFFF', border: '#1877F2', icon: '#FFFFFF' },
    Apple: scheme === 'dark' ? { bg: '#FFFFFF', fg: '#000000', border: '#FFFFFF', icon: '#000000' } : { bg: '#000000', fg: '#FFFFFF', border: '#000000', icon: '#FFFFFF' },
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
              accessibilityRole="button"
              accessibilityLabel={`${p.label} ile ${verb}`}
              style={({ pressed }) => [styles.button, { backgroundColor: b.bg, borderColor: b.border }, pressed && { opacity: 0.8 }]}>
              <Ionicons name={p.icon} size={19} color={b.icon} />
              <Text style={{ color: b.fg, fontWeight: '700', fontSize: 14 }}>{p.label}</Text>
            </Pressable>
          );
        })}
      </View>
      {providers.some((p) => p.enabled) ? null : (
        <AppText variant="caption" color={c.textMuted} style={{ textAlign: 'center', marginTop: Spacing.sm, fontSize: 12 }}>
          Sosyal hesapla giriş çok yakında etkinleşecek.
        </AppText>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  divider: { flexDirection: 'row', alignItems: 'center', gap: Spacing.md, marginVertical: Spacing.lg },
  line: { flex: 1, height: StyleSheet.hairlineWidth },
  row: { flexDirection: 'row', gap: Spacing.sm },
  button: { flex: 1, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 8, minHeight: 48, borderRadius: Radius.md, borderWidth: 1 },
});
