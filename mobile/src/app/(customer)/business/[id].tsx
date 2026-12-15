import { Ionicons } from '@expo/vector-icons';
import { LinearGradient } from 'expo-linear-gradient';
import { router, Stack, useLocalSearchParams } from 'expo-router';
import { Linking, Platform, Pressable, StyleSheet, Text, View } from 'react-native';

import { api } from '@/api';
import { AppMap } from '@/components/app-map';
import { FavoriteButton, toggleFavorite } from '@/components/business-card';
import { AppText, Avatar, Button, Card, EmptyState, ErrorBanner, LoadingView, Row, Screen, SectionHeader, type IconName } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { dayName, formatDuration, formatPrice, formatTime } from '@/utils/format';
import { formatPhone } from '@/utils/phone';
import { sectorIcon } from '@/utils/sector';

function QuickAction({ icon, label, onPress, disabled }: { icon: IconName; label: string; onPress: () => void; disabled?: boolean }) {
  const c = useTheme();
  return (
    <Pressable
      onPress={onPress}
      disabled={disabled}
      accessibilityRole="button"
      style={({ pressed }) => [styles.action, { backgroundColor: c.card, borderColor: c.border, opacity: disabled ? 0.45 : pressed ? 0.7 : 1 }]}>
      <View style={[styles.actionIcon, { backgroundColor: c.primarySoft }]}>
        <Ionicons name={icon} size={18} color={c.primary} />
      </View>
      <AppText variant="caption" color={c.text} style={{ fontWeight: '600', fontSize: 13 }}>
        {label}
      </AppText>
    </Pressable>
  );
}

export default function BusinessDetailScreen() {
  const c = useTheme();
  const { id } = useLocalSearchParams<{ id: string }>();
  const businessId = Number(id);
  const { data: b, loading, error, refresh, refreshing, setData } = useApi(() => api.businesses.get(businessId), [businessId]);

  if (loading) return <LoadingView />;
  if (!b) return <Screen edges={[]}>{error ? <ErrorBanner message={error} onRetry={refresh} /> : null}</Screen>;

  const address = [b.info.address, b.info.region, b.info.city].filter(Boolean).join(', ');
  const phone = formatPhone(b.phoneCountryCode, b.phoneNumber);
  const coords = b.info.latitude != null && b.info.longitude != null ? { latitude: b.info.latitude, longitude: b.info.longitude } : null;
  const today = new Date().getDay();
  const dayIndex = { Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3, Thursday: 4, Friday: 5, Saturday: 6 } as const;

  const onFavorite = () => void toggleFavorite(b, (isFavorite) => setData((x) => (x ? { ...x, isFavorite } : x)));
  const directions = () => {
    if (!coords) return;
    const q = `${coords.latitude},${coords.longitude}`;
    const url = Platform.select({
      ios: `http://maps.apple.com/?daddr=${q}`,
      default: `https://www.google.com/maps/dir/?api=1&destination=${q}`,
    });
    void Linking.openURL(url);
  };

  return (
    <Screen
      edges={[]}
      refreshing={refreshing}
      onRefresh={refresh}
      hero={
        <LinearGradient colors={[c.heroFrom, c.heroTo]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={styles.hero}>
          <View style={styles.bubble} />
          <Row gap={Spacing.md} style={styles.heroInner}>
            <View style={styles.avatarRing}>
              <Avatar name={b.name} size={68} />
            </View>
            <View style={{ flex: 1 }}>
              <Text style={styles.name} numberOfLines={2}>
                {b.name}
              </Text>
              <Row gap={5} style={{ marginTop: 4 }}>
                <Ionicons name={sectorIcon(b.sectorName)} size={14} color="rgba(255,255,255,0.85)" />
                <Text style={styles.meta} numberOfLines={1}>
                  {[b.sectorName, b.info.city].filter(Boolean).join(' · ')}
                </Text>
              </Row>
            </View>
            <FavoriteButton light active={b.isFavorite} onPress={onFavorite} />
          </Row>
        </LinearGradient>
      }>
      <Stack.Screen options={{ title: '', headerStyle: { backgroundColor: c.heroFrom }, headerTintColor: '#FFFFFF', headerShadowVisible: false }} />

      <Row gap={Spacing.sm} style={{ marginBottom: Spacing.sm }}>
        <QuickAction icon="call-outline" label="Ara" onPress={() => Linking.openURL(`tel:${b.phoneCountryCode}${b.phoneNumber}`)} />
        <QuickAction icon="navigate-outline" label="Yol tarifi" onPress={directions} disabled={!coords} />
        <QuickAction icon={b.isFavorite ? 'heart' : 'heart-outline'} label={b.isFavorite ? 'Favoride' : 'Favorile'} onPress={onFavorite} />
      </Row>

      <SectionHeader title="Hizmetler" />
      {b.services.length === 0 ? (
        <EmptyState icon="cut-outline" title="Henüz hizmet yok" message="Bu işletme henüz hizmet eklemedi." />
      ) : (
        b.services.map((s) => (
          <Card key={s.no} style={{ marginBottom: Spacing.sm }}>
            <Row style={{ alignItems: 'center' }}>
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }}>{s.name}</AppText>
                {s.description ? <AppText variant="caption">{s.description}</AppText> : null}
                <Row gap={Spacing.md} style={{ marginTop: 6 }}>
                  <Row gap={4}>
                    <Ionicons name="time-outline" size={14} color={c.textSecondary} />
                    <AppText variant="caption">{formatDuration(s.duration)}</AppText>
                  </Row>
                  <AppText color={c.primary} style={{ fontWeight: '800' }}>
                    {formatPrice(s.price)}
                  </AppText>
                </Row>
              </View>
              <Button size="sm" title="Randevu al" onPress={() => router.push({ pathname: '/book', params: { businessId: b.no, serviceId: s.no } })} />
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

      <SectionHeader title="Konum ve iletişim" />
      <Card style={{ padding: 0, overflow: 'hidden' }}>
        {coords ? (
          <Pressable onPress={directions} accessibilityLabel="Yol tarifi al">
            <View style={{ height: 160 }} pointerEvents="none">
              <AppMap center={coords} radiusKm={0.6} pin={coords} interactive={false} />
            </View>
          </Pressable>
        ) : null}
        <View style={{ padding: Spacing.lg, gap: Spacing.sm }}>
          <Row style={{ alignItems: 'flex-start' }}>
            <Ionicons name="location-outline" size={18} color={c.primary} />
            <AppText style={{ flex: 1 }} color={address ? c.text : c.textSecondary}>
              {address || 'Adres bilgisi eklenmemiş'}
            </AppText>
          </Row>
          <Row>
            <Ionicons name="call-outline" size={18} color={c.primary} />
            <AppText style={{ flex: 1 }}>{phone}</AppText>
          </Row>
          {b.info.notes ? (
            <Row style={{ alignItems: 'flex-start' }}>
              <Ionicons name="information-circle-outline" size={18} color={c.primary} />
              <AppText variant="caption" style={{ flex: 1 }}>
                {b.info.notes}
              </AppText>
            </Row>
          ) : null}
        </View>
      </Card>

      <SectionHeader title="Çalışma saatleri" />
      <Card style={{ marginBottom: Spacing.xl }}>
        {b.workHours.map((w) => {
          const isToday = dayIndex[w.dayOfWeek] === today;
          return (
            <Row key={w.dayOfWeek} style={{ justifyContent: 'space-between', paddingVertical: 5 }}>
              <AppText style={{ fontWeight: isToday ? '800' : '400' }} color={isToday ? c.primary : c.text}>
                {dayName(w.dayOfWeek)}
                {isToday ? ' · bugün' : ''}
              </AppText>
              <AppText style={{ fontWeight: isToday ? '800' : '400' }} color={!w.isActive ? c.textSecondary : isToday ? c.primary : c.text}>
                {w.isActive ? `${formatTime(w.startHour)} – ${formatTime(w.endHour)}` : 'Kapalı'}
              </AppText>
            </Row>
          );
        })}
      </Card>
    </Screen>
  );
}

const styles = StyleSheet.create({
  hero: { borderBottomLeftRadius: Radius.xl, borderBottomRightRadius: Radius.xl, overflow: 'hidden' },
  heroInner: { paddingHorizontal: Spacing.lg, paddingTop: Spacing.sm, paddingBottom: Spacing.xl, width: '100%', maxWidth: 640, alignSelf: 'center' },
  bubble: { position: 'absolute', top: -70, right: -40, width: 200, height: 200, borderRadius: 100, backgroundColor: 'rgba(255,255,255,0.09)' },
  avatarRing: { padding: 3, borderRadius: 26, backgroundColor: 'rgba(255,255,255,0.3)' },
  name: { color: '#FFFFFF', fontSize: 22, fontWeight: '800', letterSpacing: -0.3 },
  meta: { color: 'rgba(255,255,255,0.85)', fontSize: 14, flex: 1 },
  action: { flex: 1, alignItems: 'center', gap: 6, paddingVertical: Spacing.md, borderRadius: Radius.lg, borderWidth: StyleSheet.hairlineWidth },
  actionIcon: { width: 36, height: 36, borderRadius: 18, alignItems: 'center', justifyContent: 'center' },
});
