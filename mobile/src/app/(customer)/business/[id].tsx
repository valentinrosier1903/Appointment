import { Ionicons } from '@expo/vector-icons';
import { router, Stack, useLocalSearchParams } from 'expo-router';
import { Linking, View } from 'react-native';

import { api } from '@/api';
import { AppText, Avatar, Button, Card, EmptyState, ErrorBanner, LoadingView, Row, Screen, SectionHeader } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { dayName, formatDuration, formatPrice, formatTime } from '@/utils/format';

export default function BusinessDetailScreen() {
  const c = useTheme();
  const { id } = useLocalSearchParams<{ id: string }>();
  const businessId = Number(id);
  const { data: b, loading, error, refresh, refreshing } = useApi(() => api.businesses.get(businessId), [businessId]);

  if (loading) return <LoadingView />;
  if (!b) return <Screen edges={[]}>{error ? <ErrorBanner message={error} onRetry={refresh} /> : null}</Screen>;

  const address = [b.info.address, b.info.city].filter(Boolean).join(', ');
  const phone = `${b.phoneCountryCode} ${b.phoneNumber}`.trim();

  return (
    <Screen edges={[]} refreshing={refreshing} onRefresh={refresh}>
      <Stack.Screen options={{ title: b.name }} />
      <Row gap={Spacing.md} style={{ marginBottom: Spacing.lg }}>
        <Avatar name={b.name} size={64} />
        <View style={{ flex: 1 }}>
          <AppText variant="heading">{b.name}</AppText>
          {b.sectorName ? <AppText variant="caption">{b.sectorName}</AppText> : null}
        </View>
      </Row>

      <Card>
        {address ? (
          <Row style={{ marginBottom: Spacing.sm }}>
            <Ionicons name="location-outline" size={18} color={c.primary} />
            <AppText style={{ flex: 1 }}>{address}</AppText>
          </Row>
        ) : null}
        <Row>
          <Ionicons name="call-outline" size={18} color={c.primary} />
          <AppText style={{ flex: 1 }}>{phone}</AppText>
          <Button size="sm" variant="secondary" icon="call" title="Ara" onPress={() => Linking.openURL(`tel:${phone.replace(/\s/g, '')}`)} />
        </Row>
        {b.info.notes ? (
          <AppText variant="caption" style={{ marginTop: Spacing.md }}>
            {b.info.notes}
          </AppText>
        ) : null}
      </Card>

      <SectionHeader title="Hizmetler" />
      {b.services.length === 0 ? (
        <EmptyState icon="cut-outline" title="Henüz hizmet yok" message="Bu işletme henüz hizmet eklemedi." />
      ) : (
        b.services.map((s) => (
          <Card key={s.no} style={{ marginBottom: Spacing.sm }}>
            <Row style={{ alignItems: 'flex-start' }}>
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }}>{s.name}</AppText>
                {s.description ? <AppText variant="caption">{s.description}</AppText> : null}
                <Row gap={Spacing.md} style={{ marginTop: 6 }}>
                  <Row gap={4}>
                    <Ionicons name="time-outline" size={14} color={c.textSecondary} />
                    <AppText variant="caption">{formatDuration(s.duration)}</AppText>
                  </Row>
                  <AppText variant="caption" color={c.text} style={{ fontWeight: '700' }}>
                    {formatPrice(s.price)}
                  </AppText>
                </Row>
              </View>
              <Button
                size="sm"
                title="Seç"
                onPress={() => router.push({ pathname: '/book', params: { businessId: b.no, serviceId: s.no } })}
              />
            </Row>
          </Card>
        ))
      )}

      {b.employees.length > 0 ? (
        <>
          <SectionHeader title="Ekip" />
          <Row gap={Spacing.lg} style={{ flexWrap: 'wrap' }}>
            {b.employees.map((e) => (
              <View key={e.no} style={{ alignItems: 'center', width: 72 }}>
                <Avatar name={e.fullName} size={52} />
                <AppText variant="caption" numberOfLines={1} style={{ marginTop: 4 }}>
                  {e.fullName}
                </AppText>
              </View>
            ))}
          </Row>
        </>
      ) : null}

      <SectionHeader title="Çalışma saatleri" />
      <Card style={{ marginBottom: Spacing.xl }}>
        {b.workHours.map((w) => (
          <Row key={w.dayOfWeek} style={{ justifyContent: 'space-between', paddingVertical: 4 }}>
            <AppText>{dayName(w.dayOfWeek)}</AppText>
            <AppText color={w.isActive ? c.text : c.textSecondary}>
              {w.isActive ? `${formatTime(w.startHour)} – ${formatTime(w.endHour)}` : 'Kapalı'}
            </AppText>
          </Row>
        ))}
      </Card>
    </Screen>
  );
}
