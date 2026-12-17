import { router } from 'expo-router';
import { Clock, Eye, MapPin, Megaphone, Share2, Store, Users } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { api, API_URL } from '@/api';
import { RoleSwitchSection, ThemeSection } from '@/components/preferences';
import { AccountSection } from '@/components/profile-section';
import { AppText, Avatar, Button, Card, ErrorBanner, ListGroup, ListRow, LoadingView, Screen, ScreenHeader, Section } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { formatPhone } from '@/utils/phone';
import { shareBusiness } from '@/utils/share';
import { summarizeHours } from '@/utils/work-hours';

export default function BusinessSettingsScreen() {
  const { colors } = useTheme();
  const { data: b, loading, error, refresh, refreshing } = useApi(() => api.myBusiness.get());
  const [sharing, setSharing] = useState(false);

  async function share(id: number) {
    setSharing(true);
    await shareBusiness(id);
    setSharing(false);
  }

  return (
    <Screen contentStyle={styles.content} refreshing={refreshing} onRefresh={refresh}>
      <View>
        <ScreenHeader title="İşletme" subtitle="Profiliniz, konumunuz ve tercihleriniz" />
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? <LoadingView /> : null}
        {b ? (
          <Card style={styles.card}>
            <View style={styles.profile}>
              <Avatar name={b.name} size={64} shape="square" />
              <View style={styles.fill}>
                <AppText variant="section">{b.name}</AppText>
                {[[b.sectorName, b.info.city].filter(Boolean).join(' · '), b.mail, formatPhone(b.phoneCountryCode, b.phoneNumber)].filter(Boolean).map((line) => (
                  <AppText key={line} variant="caption" color={colors.textMuted} numberOfLines={1}>
                    {line}
                  </AppText>
                ))}
              </View>
            </View>
            <View style={styles.actions}>
              <Button size="sm" icon={Share2} title="Sayfamı paylaş" style={styles.fill} loading={sharing} onPress={() => void share(b.no)} />
              <Button size="sm" variant="secondary" icon={Eye} title="Önizle" onPress={() => router.push(`/i/${b.no}`)} />
            </View>
          </Card>
        ) : null}
      </View>

      <RoleSwitchSection />

      <Section title="Yönetim">
        <ListGroup>
          <ListRow icon={Store} title="İşletme bilgileri" subtitle="Ad, sektör, telefon, adres" onPress={() => router.push('/business-edit')} />
          <ListRow
            icon={MapPin}
            title="Haritadaki konum"
            subtitle={!b ? undefined : b.info.latitude != null ? 'Konum kayıtlı · müşteriler sizi haritada görüyor' : 'Konum eklenmedi · haritada görünmüyorsunuz'}
            onPress={() => router.push({ pathname: '/business-edit', params: { section: 'location' } })}
          />
          <ListRow
            icon={Clock}
            title="Çalışma saatleri"
            subtitle={!b ? undefined : b.workHours.some((w) => w.isActive) ? summarizeHours(b.workHours) : 'Tüm günler kapalı'}
            onPress={() => router.push('/work-hours')}
          />
          <ListRow icon={Users} title="Müşteriler" subtitle="Müşteri ekleyin, rehberinizden aktarın" onPress={() => router.push('/customers')} />
          <ListRow icon={Megaphone} title="Duyurular" subtitle="Müşterilerinize toplu bildirim gönderin" onPress={() => router.push('/announcements')} />
        </ListGroup>
      </Section>

      <ThemeSection />
      <AccountSection />

      {__DEV__ ? (
        <AppText variant="small" color={colors.textMuted} style={styles.dev}>
          {`API: ${API_URL}`}
        </AppText>
      ) : null}
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.xl },
  card: { gap: spacing.md },
  actions: { flexDirection: 'row', gap: spacing.xs },
  profile: { flexDirection: 'row', alignItems: 'center', gap: 14 },
  dev: { textAlign: 'center' },
});
