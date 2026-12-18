import { router } from 'expo-router';
import { KeyRound, LogOut } from 'lucide-react-native';

import { useAuth } from '@/auth/auth-context';
import { confirm, ListGroup, ListRow, Section } from './ui';

/** Şifre değiştirme ve çıkış. Şifre hesaba aittir; tüm modlarda aynıdır. */
export function AccountSection() {
  const { logout } = useAuth();
  return (
    <Section title="Hesap">
      <ListGroup>
        <ListRow icon={KeyRound} title="Şifre değiştir" onPress={() => router.push('/change-password')} />
        <ListRow
          icon={LogOut}
          title="Çıkış yap"
          danger
          onPress={async () => {
            if (await confirm('Çıkış', 'Hesabınızdan çıkış yapılsın mı?', 'Çıkış yap', true)) await logout();
          }}
        />
      </ListGroup>
    </Section>
  );
}
