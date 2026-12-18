import { router } from 'expo-router';
import { ArrowLeftRight, Moon, Smartphone, Sun } from 'lucide-react-native';
import { useState } from 'react';
import { ActivityIndicator } from 'react-native';

import { ApiError } from '@/api/client';
import { useAuth } from '@/auth/auth-context';
import { errorMessage } from '@/hooks/use-api';
import { useTheme, type ThemePreference } from '@/theme';
import { AppText, confirm, IconButton, ListGroup, ListRow, notify, Section, Segmented } from './ui';

/** Görünüm: Sistem / Açık / Koyu. Seçim cihazda saklanır. */
export function ThemeSection() {
  const { colors, preference, setPreference, scheme, isModeDefault } = useTheme();
  const name = scheme === 'dark' ? 'koyu' : 'açık';
  return (
    <Section title="Görünüm">
      <Segmented<ThemePreference>
        value={isModeDefault ? scheme : preference}
        onChange={setPreference}
        options={[
          { value: 'system', label: 'Sistem', icon: Smartphone },
          { value: 'light', label: 'Açık', icon: Sun },
          { value: 'dark', label: 'Koyu', icon: Moon },
        ]}
      />
      <AppText variant="caption" color={colors.textMuted}>
        {isModeDefault
          ? `Varsayılan ${name} tema kullanılıyor. Cihaz ayarını izlemek için Sistem seçeneğine dokunun.`
          : preference === 'system'
            ? `Cihaz ayarını izliyor (şu an ${name}).`
            : `${preference === 'dark' ? 'Koyu' : 'Açık'} tema her zaman kullanılır.`}
      </AppText>
    </Section>
  );
}

/** Aynı e-postayla ayrı bir müşteri hesabı var; geçiş için önce bağlanması gerekir. */
export const needsLink = (e: unknown) => e instanceof ApiError && e.status === 409;

/**
 * İşletme ↔ müşteri modu geçişi.
 * İşletme hesabı her zaman müşteri moduna geçebilir (profil ilk geçişte oluşturulur);
 * müşteri yalnızca bir işletmeye bağlıysa (canSwitchRole) işletme moduna dönebilir.
 */
export function useRoleSwitch() {
  const { user, switchRole } = useAuth();
  const [loading, setLoading] = useState(false);
  const toCustomer = user?.role === 'Business';
  const available = !!user && user.role !== 'Employee' && (toCustomer || user.canSwitchRole === true);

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
      setLoading(false);
      if (toCustomer && needsLink(e)) router.push('/link-customer');
      else notify('Geçiş yapılamadı', errorMessage(e));
    }
  }

  return { available, toCustomer, loading, run };
}

/** Ekran başlığındaki ikonlu hızlı geçiş. */
export function RoleSwitchButton() {
  const { available, toCustomer, loading, run } = useRoleSwitch();
  if (!available) return null;
  return <IconButton icon={ArrowLeftRight} label={toCustomer ? 'Müşteri moduna geç' : 'İşletme moduna geç'} onPress={run} disabled={loading} />;
}

export function RoleSwitchSection() {
  const { colors } = useTheme();
  const { available, toCustomer, loading, run } = useRoleSwitch();
  if (!available) return null;
  return (
    <ListGroup>
      <ListRow
        icon={ArrowLeftRight}
        title={toCustomer ? 'Müşteri moduna geç' : 'İşletme moduna geç'}
        subtitle={toCustomer ? 'Aynı hesapla başka işletmelerden randevu alın' : 'Randevularınızı ve ekibinizi yönetin'}
        onPress={loading ? undefined : run}
        right={loading ? <ActivityIndicator color={colors.accent} /> : undefined}
      />
    </ListGroup>
  );
}
