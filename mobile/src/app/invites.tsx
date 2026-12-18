import { Redirect, router } from 'expo-router';
import { Store } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, type EmployeeInvitation } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, Card, confirm, EmptyState, ErrorBanner, Icon, InfoNote, LoadingView, notify, Screen, ScreenHeader } from '@/components/ui';
import { errorMessage, useApi } from '@/hooks/use-api';
import { useLiveReload, useNotifications } from '@/notifications';
import { radius, spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';
import { goBack } from '@/utils/links';

/** Hesaba gelen ekip davetleri. Her modda açılabildiği için rol gruplarının dışında durur. */
export default function InvitesScreen() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  return <InviteList />;
}

function InviteList() {
  const { acceptInvite } = useAuth();
  const { reloadInvites } = useNotifications();
  const { data, loading, error, refreshing, refresh, reload, setData } = useApi(() => api.account.invites());
  const [busy, setBusy] = useState<number | null>(null);
  useLiveReload(reload);

  async function accept(invite: EmployeeInvitation) {
    setBusy(invite.id);
    try {
      await acceptInvite(invite.id);
      reloadInvites();
      notify('Ekibe katıldınız', `${invite.businessName} için çalışan modundasınız. Profilinizden istediğiniz zaman müşteri moduna geçebilirsiniz.`);
      router.replace('/');
    } catch (e) {
      setBusy(null);
      notify('Davet kabul edilemedi', errorMessage(e));
      void reload();
    }
  }

  async function decline(invite: EmployeeInvitation) {
    if (!(await confirm('Daveti reddet', `${invite.businessName} ekibine katılmak istemediğiniz işletmeye bildirilir.`, 'Reddet', true))) return;
    setBusy(invite.id);
    try {
      await api.account.declineInvite(invite.id);
      setData((list) => list?.filter((i) => i.id !== invite.id) ?? list);
      reloadInvites();
    } catch (e) {
      notify('İşlem başarısız', errorMessage(e));
      void reload();
    } finally {
      setBusy(null);
    }
  }

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader small title="Ekip davetleri" onBack={goBack} />
      <View style={styles.list}>
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : !data?.length ? (
          error ? null : (
            <EmptyState message="Bekleyen davet yok. Bir işletme sizi e-postanızla ekibine davet ettiğinde burada görünür." />
          )
        ) : (
          <>
            <InfoNote>Kabul ettiğinizde bu işletmenin çalışanı olursunuz: size alınan randevuları görür ve bildirim alırsınız. Müşteri hesabınız aynen kalır.</InfoNote>
            {data.map((invite) => (
              <InviteCard key={invite.id} invite={invite} busy={busy === invite.id} disabled={busy !== null} onAccept={() => void accept(invite)} onDecline={() => void decline(invite)} />
            ))}
          </>
        )}
      </View>
    </Screen>
  );
}

function InviteCard({ invite, busy, disabled, onAccept, onDecline }: { invite: EmployeeInvitation; busy: boolean; disabled: boolean; onAccept: () => void; onDecline: () => void }) {
  const { colors } = useTheme();
  return (
    <Card style={styles.card}>
      <View style={styles.row}>
        <View style={[styles.icon, { backgroundColor: colors.accentSoft }]}>
          <Icon icon={Store} color={colors.accentSoftText} />
        </View>
        <View style={styles.fill}>
          <AppText variant="section">{invite.businessName}</AppText>
          <AppText variant="note" color={colors.textSecondary}>
            {`Sizi "${invite.fullName}" adıyla ekibine davet ediyor.`}
          </AppText>
          <AppText variant="small" color={colors.textMuted} style={styles.time}>
            {`${formatDateTime(invite.expiresAt)} tarihine kadar geçerli`}
          </AppText>
        </View>
      </View>
      <View style={styles.actions}>
        <Button title="Kabul et" style={styles.fill} loading={busy} disabled={disabled && !busy} onPress={onAccept} />
        <Button title="Reddet" variant="secondary" disabled={disabled} onPress={onDecline} />
      </View>
    </Card>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  list: { gap: spacing.sm },
  card: { gap: spacing.md },
  row: { flexDirection: 'row', gap: spacing.sm },
  icon: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
  time: { marginTop: 6 },
  actions: { flexDirection: 'row', gap: spacing.xs },
});
