import { router } from 'expo-router';
import { DoorOpen, UserPlus } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { useEmployeeProfile } from '@/auth/employee-profile';
import { useAuth } from '@/auth/auth-context';
import { RoleSwitchSection, ThemeSection } from '@/components/preferences';
import { AccountSection } from '@/components/profile-section';
import { AppText, Avatar, Card, confirm, ErrorBanner, InfoNote, ListGroup, ListRow, LoadingView, notify, Screen, ScreenHeader } from '@/components/ui';
import { errorMessage } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';

export default function EmployeeProfileScreen() {
  const { colors } = useTheme();
  const { data: me, loading, error, refresh, refreshing } = useEmployeeProfile();
  const { leaveBusiness } = useAuth();

  async function leave() {
    if (!me) return;
    const ok = await confirm('İşletmeden ayrıl', `${me.businessName} ekibinden çıkarsınız; işletmeye bildirilir. Hesabınız ve müşteri olarak aldığınız randevular aynen kalır.`, 'Ayrıl', true);
    if (!ok) return;
    try {
      await leaveBusiness();
    } catch (e) {
      notify('Ayrılma işlemi yapılamadı', errorMessage(e));
    }
  }
  return (
    <Screen contentStyle={styles.content} refreshing={refreshing} onRefresh={refresh}>
      <View>
        <ScreenHeader title="Profil" subtitle={me?.businessName} />
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? <LoadingView /> : null}
        {me ? (
          <Card style={styles.card}>
            <Avatar name={me.fullName} size={64} />
            <View style={styles.fill}>
              <AppText variant="section">{me.fullName}</AppText>
              {[me.email, me.mobileNo].filter(Boolean).map((line) => (
                <AppText key={line} variant="caption" color={colors.textMuted} numberOfLines={1}>
                  {line}
                </AppText>
              ))}
            </View>
          </Card>
        ) : null}
      </View>
      {me?.permission.addedCustomer ? (
        <ListGroup>
          <ListRow icon={UserPlus} title="Müşteri ekle" subtitle="İşletmenin müşteri listesine kaydedilir" onPress={() => router.push('/add-customer')} />
        </ListGroup>
      ) : null}
      <InfoNote>Ad, telefon ve yetkilerinizi işletmeniz yönetir.</InfoNote>
      <RoleSwitchSection />
      <ThemeSection />
      <AccountSection />
      {me ? (
        <ListGroup>
          <ListRow icon={DoorOpen} title="İşletmeden ayrıl" subtitle={me.businessName} danger onPress={() => void leave()} />
        </ListGroup>
      ) : null}
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.xl },
  card: { flexDirection: 'row', alignItems: 'center', gap: 14 },
});
