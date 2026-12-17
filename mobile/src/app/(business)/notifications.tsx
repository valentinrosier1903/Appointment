import { CalendarX } from 'lucide-react-native';
import { useEffect } from 'react';
import { StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Card, EmptyState, ErrorBanner, Icon, LoadingView, Screen, ScreenHeader, Tag } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';
import { formatDateTime } from '@/utils/format';
import { goBack } from '@/utils/links';

export default function NotificationsScreen() {
  const { colors } = useTheme();
  const { data, loading, error, refreshing, refresh } = useApi(() => api.notifications.list());

  // Liste görüldüğünde hepsi okundu sayılır; bu ekrandaki "yeni" işareti ilk yüklenen hâliyle kalır.
  const hasUnread = data?.some((n) => !n.isRead) ?? false;
  useEffect(() => {
    if (hasUnread) api.notifications.readAll().catch(() => undefined);
  }, [hasUnread]);

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader small title="Bildirimler" onBack={goBack} />
      <View style={styles.list}>
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : !data?.length ? (
          error ? null : <EmptyState message="Bildirim yok. Müşteriler randevularını iptal ettiğinde burada görürsünüz." />
        ) : (
          data.map((n) => (
            <Card key={n.no} style={[styles.card, !n.isRead && { borderColor: colors.accent }]}>
              <View style={[styles.icon, { backgroundColor: colors.dangerBg }]}>
                <Icon icon={CalendarX} color={colors.dangerText} />
              </View>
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
          ))
        )}
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  list: { gap: spacing.sm },
  card: { flexDirection: 'row', gap: spacing.sm },
  icon: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
  title: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  time: { marginTop: 6 },
});
