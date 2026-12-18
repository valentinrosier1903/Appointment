import { router } from 'expo-router';
import { ArrowLeftRight, Briefcase, MailPlus, Moon, Smartphone, Store, Sun, User } from 'lucide-react-native';
import { useState } from 'react';
import { ActivityIndicator } from 'react-native';

import type { AuthMode, Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { errorMessage } from '@/hooks/use-api';
import { useNotifications } from '@/notifications';
import { useTheme, type ThemePreference } from '@/theme';
import { AppText, IconButton, ListGroup, ListRow, notify, Section, Segmented, Sheet, type LucideIcon } from './ui';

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

const MODE_ICON: Record<Role, LucideIcon> = { Business: Store, Employee: Briefcase, Customer: User };
const SWITCH_LABEL: Record<Role, string> = { Business: 'İşletme moduna geç', Employee: 'Çalışan moduna geç', Customer: 'Müşteri moduna geç' };

const modeTitle = (m: AuthMode) => (m.role === 'Customer' ? 'Müşteri modu' : m.name);
const modeSubtitle = (m: AuthMode) =>
  m.role === 'Customer' ? 'Aynı hesapla başka işletmelerden randevu alın' : m.role === 'Business' ? 'İşletmeniz: randevuları ve ekibi yönetin' : 'Çalıştığınız işletme: randevularınızı görün';

/**
 * Tek hesabın modları arasında geçiş: müşteri, sahibi olduğu işletme ve çalıştığı işletmeler.
 * Yeniden giriş gerekmez; mod değişince alan koruması (layout) doğru sekmelere yönlendirir.
 */
export function useModeSwitch() {
  const { user, switchMode } = useAuth();
  const [loading, setLoading] = useState(false);
  const others = (user?.modes ?? []).filter((m) => m.role !== user?.role || m.id !== user?.id);

  async function run(mode: AuthMode) {
    setLoading(true);
    try {
      await switchMode(mode.role, mode.id);
    } catch (e) {
      notify('Geçiş yapılamadı', errorMessage(e));
    } finally {
      setLoading(false);
    }
  }

  return { others, loading, run };
}

/** Ekran başlığındaki ikonlu hızlı geçiş: tek seçenek varsa doğrudan geçer, fazlaysa listeyi açar. */
export function RoleSwitchButton() {
  const { others, loading, run } = useModeSwitch();
  const [open, setOpen] = useState(false);
  if (others.length === 0) return null;
  const single = others.length === 1 ? others[0] : null;
  return (
    <>
      <IconButton icon={ArrowLeftRight} label={single ? SWITCH_LABEL[single.role] : 'Mod değiştir'} onPress={() => (single ? void run(single) : setOpen(true))} disabled={loading} />
      <Sheet visible={open} onClose={() => setOpen(false)} title="Mod değiştir">
        <ListGroup>
          {others.map((m) => (
            <ListRow
              key={`${m.role}-${m.id}`}
              icon={MODE_ICON[m.role]}
              title={modeTitle(m)}
              subtitle={modeSubtitle(m)}
              onPress={() => {
                setOpen(false);
                void run(m);
              }}
            />
          ))}
        </ListGroup>
      </Sheet>
    </>
  );
}

/** Profil / ayarlar ekranındaki bölüm: diğer modlar, bekleyen ekip davetleri ve (işletmesi yoksa) işletme açma. */
export function RoleSwitchSection() {
  const { colors } = useTheme();
  const { user } = useAuth();
  const { inviteCount } = useNotifications();
  const { others, loading, run } = useModeSwitch();
  if (!user) return null;
  const canOpenBusiness = !user.modes.some((m) => m.role === 'Business');
  if (others.length === 0 && inviteCount === 0 && !canOpenBusiness) return null;
  return (
    <Section title="Modlarım">
      <ListGroup>
        {inviteCount > 0 ? (
          <ListRow icon={MailPlus} title="Ekip davetleri" subtitle={`${inviteCount} işletme sizi ekibine davet etti`} onPress={() => router.push('/invites')} />
        ) : null}
        {others.map((m) => (
          <ListRow
            key={`${m.role}-${m.id}`}
            icon={MODE_ICON[m.role]}
            title={m.role === 'Customer' ? SWITCH_LABEL.Customer : `${m.name}`}
            subtitle={modeSubtitle(m)}
            onPress={loading ? undefined : () => void run(m)}
            right={loading ? <ActivityIndicator color={colors.accent} /> : undefined}
          />
        ))}
        {canOpenBusiness ? (
          <ListRow icon={Store} title="İşletme hesabı aç" subtitle="Bu hesapla kendi işletmenizin randevularını yönetin" onPress={() => router.push('/open-business')} />
        ) : null}
      </ListGroup>
    </Section>
  );
}
