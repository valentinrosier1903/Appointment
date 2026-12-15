import { Ionicons } from '@expo/vector-icons';
import { useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';

import { useAuth } from '@/auth/auth-context';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { useAppTheme, type ThemePreference } from '@/theme/theme-context';
import { AppText, Button, Card, confirm, notify, Row, SectionHeader, Segmented } from './ui';

/** Görünüm: Sistem / Açık / Koyu. Seçim cihazda saklanır. */
export function ThemeSection() {
  const { preference, setPreference, scheme } = useAppTheme();
  return (
    <View>
      <SectionHeader title="Görünüm" />
      <Card>
        <Segmented<ThemePreference>
          value={preference}
          onChange={setPreference}
          options={[
            { value: 'system', label: 'Sistem', icon: 'phone-portrait-outline' },
            { value: 'light', label: 'Açık', icon: 'sunny-outline' },
            { value: 'dark', label: 'Koyu', icon: 'moon-outline' },
          ]}
        />
        <AppText variant="caption" style={{ marginTop: Spacing.sm }}>
          {preference === 'system' ? `Cihaz ayarını izliyor (şu an ${scheme === 'dark' ? 'koyu' : 'açık'}).` : `${preference === 'dark' ? 'Koyu' : 'Açık'} tema her zaman kullanılır.`}
        </AppText>
      </Card>
    </View>
  );
}

/**
 * İşletme ↔ müşteri modu geçişi.
 * İşletme hesabı her zaman müşteri moduna geçebilir (profil ilk geçişte oluşturulur);
 * müşteri yalnızca bir işletmeye bağlıysa (canSwitchRole) işletme moduna dönebilir.
 */
export function useRoleSwitch() {
  const { user, switchRole } = useAuth();
  const [loading, setLoading] = useState(false);
  const toCustomer = user?.role === 'Business';
  const available = !!user && (toCustomer || user.canSwitchRole === true);

  async function run() {
    if (
      toCustomer &&
      !(await confirm('Müşteri moduna geç', 'Diğer işletmelerden randevu alabilmeniz için işletme hesabınıza bağlı bir müşteri profili kullanılır. İstediğiniz zaman işletme moduna dönebilirsiniz.', 'Geç'))
    )
      return;
    setLoading(true);
    try {
      await switchRole();
      // Rol değişince alan koruması (layout) doğru sekmelere yönlendirir.
    } catch (e) {
      notify('Geçiş yapılamadı', errorMessage(e));
      setLoading(false);
    }
  }

  return { available, toCustomer, loading, run };
}

/** Başlıktaki (Hero) hızlı geçiş düğmesi. */
export function RoleSwitchHeroButton() {
  const { available, toCustomer, loading, run } = useRoleSwitch();
  if (!available) return null;
  return (
    <Pressable
      onPress={run}
      disabled={loading}
      accessibilityRole="button"
      accessibilityLabel={toCustomer ? 'Müşteri moduna geç' : 'İşletme moduna geç'}
      style={({ pressed }) => [styles.heroSwitch, (pressed || loading) && { opacity: 0.6 }]}>
      <Ionicons name="swap-horizontal" size={16} color="#FFFFFF" />
      <Text style={styles.heroSwitchText}>{toCustomer ? 'Müşteri modu' : 'İşletme modu'}</Text>
    </Pressable>
  );
}

export function RoleSwitchSection() {
  const { available, toCustomer, loading, run } = useRoleSwitch();
  if (!available) return null;

  return (
    <View>
      <SectionHeader title="Hesap modu" />
      <Card>
        <Row gap={Spacing.md} style={{ alignItems: 'flex-start', marginBottom: Spacing.md }}>
          <View style={{ flex: 1 }}>
            <AppText style={{ fontWeight: '700' }}>{toCustomer ? 'Müşteri olarak randevu alın' : 'İşletmenizi yönetin'}</AppText>
            <AppText variant="caption" style={{ marginTop: 2 }}>
              {toCustomer
                ? 'Aynı hesapla müşteri moduna geçip başka işletmelerden randevu alabilir, favorilerinizi kaydedebilirsiniz.'
                : 'Şu an müşteri modundasınız. İşletme paneline dönüp randevularınızı yönetebilirsiniz.'}
            </AppText>
          </View>
        </Row>
        <Button icon="swap-horizontal" title={toCustomer ? 'Müşteri moduna geç' : 'İşletme moduna geç'} onPress={run} loading={loading} />
      </Card>
    </View>
  );
}

const styles = StyleSheet.create({
  heroSwitch: { flexDirection: 'row', alignItems: 'center', gap: 6, paddingHorizontal: 12, height: 40, borderRadius: 20, backgroundColor: 'rgba(255,255,255,0.2)', borderWidth: 1, borderColor: 'rgba(255,255,255,0.35)' },
  heroSwitchText: { color: '#FFFFFF', fontWeight: '700', fontSize: 13 },
});
