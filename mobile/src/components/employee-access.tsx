import { Send, UserX } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet } from 'react-native';

import { api, type Employee } from '@/api';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';
import { AppText, Button, Card, confirm, notify, Section, TextField } from './ui';

const isEmail = (value: string) => /^\S+@\S+\.\S+$/.test(value.trim());

/**
 * Çalışanın hesabı: e-postayla davet, yeniden gönderme, iptal ve hesap bağını kaldırma.
 * Kişi daveti kendi hesabıyla uygulamada onaylar; ayrı çalışan hesabı ya da kod yoktur.
 */
export function EmployeeAccessSection({ employee, onChange, onRemoved }: { employee: Employee; onChange: (e: Employee) => void; onRemoved: () => void }) {
  const { colors } = useTheme();
  const [email, setEmail] = useState(employee.loginEmail ?? employee.email ?? '');
  const [busy, setBusy] = useState(false);
  const { access, firstName, isInTeam } = employee;
  const [openedAt] = useState(() => Date.now());
  const expired = access === 'Invited' && !!employee.inviteExpiresAt && new Date(employee.inviteExpiresAt).getTime() <= openedAt;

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

  function invite() {
    if (!isEmail(email)) return notify('Geçerli bir e-posta giriniz.');
    void run(async () => {
      const next = await api.myBusiness.inviteEmployee(employee.no, email.trim());
      onChange(next);
      notify(next.access === 'Active' ? 'Hesabınıza bağlandı' : 'Davet gönderildi', next.access === 'Active' ? undefined : `${email.trim()} uygulamaya girdiğinde daveti görür. Onayladığında ekibinize katılır.`);
    });
  }

  async function revoke() {
    const active = access === 'Active';
    // Daveti hiç kabul etmemiş kayıt ekipte değildir; davet iptal edilince kayıt da silinir.
    const removes = !isInTeam;
    const ok = await confirm(
      active ? 'Hesap bağını kaldır' : 'Daveti iptal et',
      active
        ? `${firstName} çalışan moduna artık giremez ve bildirim almaz. Ekip listenizde kalır, randevuları silinmez.`
        : removes
          ? `Davet iptal edilir ve ${firstName} ekip listenizden çıkarılır.`
          : 'Gönderdiğiniz davet artık kabul edilemez.',
      active ? 'Bağı kaldır' : 'Daveti iptal et',
      true,
    );
    if (!ok) return;
    await run(async () => {
      await api.myBusiness.revokeEmployeeAccess(employee.no);
      if (removes) onRemoved();
      else onChange({ ...employee, access: 'None', loginEmail: undefined, inviteExpiresAt: undefined });
    });
  }

  return (
    <Section title="Hesap">
      <Card style={styles.card}>
        <AppText variant="cardTitle">
          {access === 'Active' ? 'Hesaba bağlı' : access === 'Invited' ? (expired ? 'Davetin süresi doldu' : 'Davet bekliyor') : 'Hesaba bağlı değil'}
        </AppText>
        <AppText variant="note" color={colors.textSecondary}>
          {access === 'Active'
            ? `${employee.loginEmail} hesabıyla giriş yapıyor. Kendi randevularını görür ve bildirim alır.`
            : access === 'Invited'
              ? `${employee.loginEmail} davet edildi${employee.inviteExpiresAt && !expired ? `; davet ${formatDateTime(employee.inviteExpiresAt)} tarihine kadar geçerli` : ''}. ${
                  isInTeam ? 'Onaylayınca kendi hesabıyla randevularını görür.' : 'Onaylayana kadar müşterilere görünmez ve randevu alamaz.'
                }`
              : 'Bu çalışan uygulamaya giremiyor. E-postasıyla davet edin; kendi hesabıyla onaylayınca randevularını görür ve bildirim alır.'}
        </AppText>

        {access === 'Active' ? null : (
          <>
            <TextField label="Davet e-postası" value={email} onChangeText={setEmail} keyboardType="email-address" autoCapitalize="none" autoComplete="email" placeholder="ornek@mail.com" />
            <Button icon={Send} title={access === 'Invited' ? 'Daveti yeniden gönder' : 'Davet et'} loading={busy} onPress={invite} />
          </>
        )}
        {access === 'None' ? null : (
          <Button variant="secondary" icon={UserX} title={access === 'Active' ? 'Hesap bağını kaldır' : 'Daveti iptal et'} disabled={busy} onPress={() => void revoke()} />
        )}
      </Card>
    </Section>
  );
}

const styles = StyleSheet.create({
  card: { gap: spacing.sm },
});
