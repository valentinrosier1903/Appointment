import { router } from 'expo-router';
import { View } from 'react-native';

import { api, API_URL } from '@/api';
import { AccountSection } from '@/components/profile-section';
import { AppText, Avatar, Card, ErrorBanner, ListItem, LoadingView, Row, Screen, SectionHeader } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { dayName, formatTime } from '@/utils/format';

export default function BusinessSettingsScreen() {
  const { data: b, loading, error, refresh, refreshing } = useApi(() => api.myBusiness.get());

  if (loading) return <LoadingView />;

  const openDays = b?.workHours.filter((w) => w.isActive) ?? [];
  const hoursSummary =
    openDays.length === 0
      ? 'Tüm günler kapalı'
      : `${openDays.length} gün açık · ${formatTime(openDays[0].startHour)}–${formatTime(openDays[0].endHour)}`;

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <AppText variant="title" style={{ marginBottom: Spacing.lg }}>
        İşletme
      </AppText>
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}

      {b ? (
        <Card>
          <Row gap={Spacing.md}>
            <Avatar name={b.name} size={56} />
            <View style={{ flex: 1 }}>
              <AppText variant="heading">{b.name}</AppText>
              <AppText variant="caption">{[b.sectorName, b.info.city].filter(Boolean).join(' · ')}</AppText>
              <AppText variant="caption">{b.mail}</AppText>
            </View>
          </Row>
        </Card>
      ) : null}

      <SectionHeader title="Yönetim" />
      <Card style={{ paddingVertical: 0 }}>
        <ListItem icon="create-outline" title="İşletme bilgileri" subtitle="Ad, sektör, telefon, adres" onPress={() => router.push('/business-edit')} />
        <ListItem icon="time-outline" title="Çalışma saatleri" subtitle={hoursSummary} onPress={() => router.push('/work-hours')} />
        <ListItem icon="people-circle-outline" title="Müşteriler" subtitle="Randevu almış müşterileriniz" onPress={() => router.push('/customers')} />
      </Card>

      {b && openDays.length > 0 ? (
        <AppText variant="caption" style={{ marginTop: Spacing.sm }}>
          Açık günler: {openDays.map((w) => dayName(w.dayOfWeek)).join(', ')}
        </AppText>
      ) : null}

      <AccountSection />
      <AppText variant="caption" style={{ textAlign: 'center', marginBottom: Spacing.lg }}>
        API: {API_URL}
      </AppText>
    </Screen>
  );
}
