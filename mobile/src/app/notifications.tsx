import { Redirect, router } from 'expo-router';
import { useEffect } from 'react';
import { Linking, Platform, Pressable, StyleSheet, View } from 'react-native';

import { api, type AppNotification, type Role } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Button, Card, EmptyState, ErrorBanner, InfoNote, LoadingView, Screen, ScreenHeader, Tag } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { NotificationIcon, screenFor, useLiveReload, useNotifications } from '@/notifications';
import { spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';
import { goBack } from '@/utils/links';

const EMPTY: Record<Role, string> = {
  Business: 'Bildirim yok. Yeni randevu talepleri ve müşteri iptalleri burada görünür.',
  Customer: 'Bildirim yok. Randevu onayları, iptaller ve işletme duyuruları burada görünür.',
  Employee: 'Bildirim yok. Size alınan randevular ve iptaller burada görünür.',
};

/** Tüm rollerde ortak olduğu için rol gruplarının dışında durur. */
export default function NotificationsScreen() {
  const { user } = useAuth();
  if (!user) return <Redirect href="/login" />;
  return <NotificationList role={user.role} />;
}

function NotificationList({ role }: { role: Role }) {
  const { colors } = useTheme();
  const { markAllRead, pushStatus } = useNotifications();
  const { data, loading, error, refreshing, refresh, reload } = useApi(() => api.notifications.list());
  useLiveReload(reload);

  // Liste görüldüğünde hepsi okundu sayılır; bu ekrandaki "yeni" işareti yüklendiği hâliyle kalır.
  const newest = data?.find((n) => !n.isRead)?.no;
  useEffect(() => {
    if (newest) markAllRead();
  }, [newest, markAllRead]);

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader small title="Bildirimler" onBack={goBack} />
      <View style={styles.list}>
        {pushStatus === 'denied' ? (
          <Card style={styles.permission}>
            <AppText variant="cardTitle">Telefon bildirimleri kapalı</AppText>
            <AppText variant="note" color={colors.textSecondary}>
              Uygulama kapalıyken randevu haberlerini alabilmek için ayarlardan bildirimlere izin verin.
            </AppText>
            <Button size="sm" title="Ayarları aç" onPress={() => void Linking.openSettings()} />
          </Card>
        ) : __DEV__ && Platform.OS !== 'web' && pushStatus === 'unavailable' ? (
          <InfoNote>Geliştirme notu: bu sürümde bildirimler yalnızca uygulama açıkken gelir (README → Bildirimler).</InfoNote>
        ) : null}
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : !data?.length ? (
          error ? null : (
            <EmptyState message={EMPTY[role]} />
          )
        ) : (
          data.map((n) => <NotificationRow key={n.no} notification={n} />)
        )}
      </View>
    </Screen>
  );
}

function NotificationRow({ notification: n }: { notification: AppNotification }) {
  const { colors } = useTheme();
  const target = screenFor(n);
  const card = (
    <Card style={[styles.card, !n.isRead && { borderColor: colors.accent }]}>
      <NotificationIcon type={n.type} />
      <View style={styles.fill}>
        <View style={styles.title}>
          <AppText variant="cardTitle" style={styles.fill}>
            {n.title}
          </AppText>
          {!n.isRead ? <Tag label="Yeni" /> : null}
        </View>
        <AppText variant="note" color={colors.textSecondary}>
          {n.body}
        </AppText>
        <AppText variant="small" color={colors.textMuted} style={styles.time}>
          {formatDateTime(n.createdAt)}
        </AppText>
      </View>
    </Card>
  );
  if (!target) return card;
  return (
    <Pressable onPress={() => router.navigate(target)} accessibilityRole="button" style={({ pressed }) => pressed && { opacity: 0.7 }}>
      {card}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  list: { gap: spacing.sm },
  permission: { gap: spacing.xs },
  card: { flexDirection: 'row', gap: spacing.sm },
  title: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  time: { marginTop: 6 },
});
