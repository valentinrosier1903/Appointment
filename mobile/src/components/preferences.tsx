import { useState } from 'react';
import { View } from 'react-native';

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

/** İşletme ↔ müşteri modu geçişi. Yalnızca user.canSwitchRole ise görünür. */
export function RoleSwitchSection() {
  const { user, switchRole } = useAuth();
  const [loading, setLoading] = useState(false);
  if (!user?.canSwitchRole) return null;

  const toCustomer = user.role === 'Business';

  async function run() {
    if (
      toCustomer &&
      !(await confirm('Müşteri moduna geç', 'Diğer işletmelerden randevu alabilmeniz için işletme hesabınıza bağlı bir müşteri profili kullanılır. İstediğiniz zaman işletme moduna dönebilirsiniz.', 'Geç'))
    )
      return;
    setLoading(true);
    try {
      await switchRole();
      // Rol değişince kök yönlendirme doğru alana (müşteri/işletme) götürür.
    } catch (e) {
      notify('Geçiş yapılamadı', errorMessage(e));
      setLoading(false);
    }
  }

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
        <Button
          variant="secondary"
          icon="swap-horizontal"
          title={toCustomer ? 'Müşteri moduna geç' : 'İşletme moduna geç'}
          onPress={run}
          loading={loading}
        />
      </Card>
    </View>
  );
}
