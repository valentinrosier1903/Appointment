import { Send, UserX } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type Employee, type EmployeeInvite } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { errorMessage } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';
import { shareText } from '@/utils/share';
import { AppText, Button, Card, confirm, notify, Section } from './ui';

/** Çalışanın uygulamaya girişi: davet kodu üretme, gönderme ve erişimi kapatma. */
export function EmployeeAccessSection({ employee, onChange }: { employee: Employee; onChange: (e: Employee) => void }) {
  const { colors } = useTheme();
  const { user } = useAuth();
  // Kod saklanmaz; yalnızca üretildiğinde görünür.
  const [invite, setInvite] = useState<EmployeeInvite | null>(null);
  const [busy, setBusy] = useState(false);
  const { access, firstName } = employee;

  const send = (code: string) =>
    shareText(
      'Davet kodu',
      `Merhaba ${firstName}, ${user?.name} sizi Randevu uygulamasına davet etti.\n\n` +
        `Davet kodunuz: ${code}\n\n` +
        `Uygulamanın giriş ekranında "Çalışan" seçeneğine, ardından "Davet kodum var" yazısına dokunun. Kod 7 gün geçerlidir.`,
    );

  async function run(action: () => Promise<void>) {
    setBusy(true);
    try {
      await action();
    } catch (e) {
      notify('İşlem başarısız', errorMessage(e));
    } finally {
      setBusy(false);
    }
  }

  const create = () =>
    run(async () => {
      const next = await api.myBusiness.inviteEmployee(employee.no);
      setInvite(next);
      onChange({ ...employee, access: 'Invited', inviteExpiresAt: next.expiresAt });
    });

  async function revoke() {
    const active = access === 'Active';
    const ok = await confirm(
      active ? 'Erişimi kapat' : 'Daveti iptal et',
      active ? `${firstName} uygulamadan hemen çıkarılır ve bildirim almaz. Randevuları silinmez.` : 'Gönderdiğiniz kod artık kullanılamaz.',
      active ? 'Erişimi kapat' : 'Daveti iptal et',
      true,
    );
    if (!ok) return;
    await run(async () => {
      await api.myBusiness.revokeEmployeeAccess(employee.no);
      setInvite(null);
      onChange({ ...employee, access: 'None', loginEmail: undefined, inviteExpiresAt: undefined });
    });
  }

  return (
    <Section title="Uygulama girişi">
      <Card style={styles.card}>
        <AppText variant="cardTitle">{access === 'Active' ? 'Uygulamayı kullanıyor' : access === 'Invited' ? 'Davet bekliyor' : 'Henüz davet edilmedi'}</AppText>
        <AppText variant="note" color={colors.textSecondary}>
          {access === 'Active'
            ? `${employee.loginEmail} ile giriş yapıyor. Kendi randevularını görür ve bildirim alır.`
            : access === 'Invited'
              ? invite
                ? 'Bu kodu çalışanınıza gönderin. Kod yalnızca şimdi görünür.'
                : `Kod ${employee.inviteExpiresAt ? formatDateTime(employee.inviteExpiresAt) : ''} tarihine kadar geçerli. Kaybolduysa yeni kod oluşturun; eskisi geçersiz olur.`
              : 'Davet ettiğinizde bir kod oluşur. Çalışanınız bu kodla kendi şifresini belirler, randevularını görür ve bildirim alır.'}
        </AppText>

        {invite && access === 'Invited' ? (
          <View style={[styles.code, { backgroundColor: colors.accentSoft }]}>
            <AppText variant="title" color={colors.accentSoftText} selectable accessibilityLabel={`Davet kodu ${invite.code.split('').join(' ')}`}>
              {invite.code}
            </AppText>
          </View>
        ) : null}

        {access === 'Active' ? null : invite && access === 'Invited' ? (
          <Button icon={Send} title="Kodu gönder" onPress={() => void send(invite.code)} />
        ) : (
          <Button icon={Send} title={access === 'Invited' ? 'Yeni kod oluştur' : 'Davet et'} loading={busy} onPress={() => void create()} />
        )}
        {access === 'None' ? null : (
          <Button variant="secondary" icon={UserX} title={access === 'Active' ? 'Erişimi kapat' : 'Daveti iptal et'} disabled={busy} onPress={() => void revoke()} />
        )}
      </Card>
    </Section>
  );
}

const styles = StyleSheet.create({
  card: { gap: spacing.sm },
  code: { alignItems: 'center', paddingVertical: spacing.md, borderRadius: radius.input },
});
