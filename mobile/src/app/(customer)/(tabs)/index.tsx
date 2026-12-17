import { router } from 'expo-router';
import { Map, MapPin, Navigation, Search, X } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';

import { api, type BusinessSummary, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { BusinessListCard, toggleFavorite } from '@/components/business-card';
import { NotificationBell } from '@/components/notification-bell';
import {
  AppText,
  Chip,
  ChipScroller,
  EmptyState,
  ErrorBanner,
  Icon,
  IconButton,
  LoadingView,
  NextAppointmentCard,
  Screen,
  Section,
  TextField,
  TextLink,
} from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { useUserLocation } from '@/hooks/use-location';
import { useLiveReload } from '@/notifications';
import { radius, spacing, useTheme } from '@/theme';
import { formatTime, sortByStart, isUpcoming } from '@/utils/format';

const openMap = () => router.navigate('/(customer)/(tabs)/map');

export default function ExploreScreen() {
  const { colors } = useTheme();
  const { user } = useAuth();
  const location = useUserLocation();
  const [sectors, setSectors] = useState<Sector[]>([]);
  const [sectorId, setSectorId] = useState<number | undefined>();
  const [search, setSearch] = useState('');
  const [debounced, setDebounced] = useState('');

  useEffect(() => {
    api.sectors().then(setSectors).catch(() => undefined);
  }, []);

  useEffect(() => {
    const t = setTimeout(() => setDebounced(search.trim()), 350);
    return () => clearTimeout(t);
  }, [search]);

  const lat = location.coords?.latitude;
  const lng = location.coords?.longitude;

  const { data, loading, error, refreshing, refresh, setData } = useApi(
    () => api.businesses.search({ search: debounced || undefined, sectorId, latitude: lat, longitude: lng }),
    [debounced, sectorId, lat, lng],
  );
  // Yüklenemezse kart gizli kalır; asıl liste etkilenmez.
  const appointments = useApi(() => api.appointments.mine());
  useLiveReload(appointments.reload);
  const next = sortByStart((appointments.data ?? []).filter(isUpcoming))[0];

  function onToggle(b: BusinessSummary) {
    void toggleFavorite(b, (isFavorite) => setData((list) => list?.map((x) => (x.no === b.no ? { ...x, isFavorite } : x))));
  }

  const filtering = !!debounced || !!sectorId;

  return (
    <Screen
      contentStyle={styles.content}
      refreshing={refreshing}
      onRefresh={() => {
        void refresh();
        void appointments.reload();
      }}>
      <View style={styles.top}>
        <View style={styles.fill}>
          <AppText color={colors.textMuted} numberOfLines={1}>{`Merhaba ${user?.name.split(' ')[0] ?? ''}`}</AppText>
          <AppText variant="title" accessibilityRole="header">
            Bugün ne yaptıralım?
          </AppText>
        </View>
        <IconButton icon={Map} label="Haritada gör" onPress={openMap} />
        <NotificationBell />
      </View>

      <TextField
        icon={Search}
        value={search}
        onChangeText={setSearch}
        placeholder="İşletme, hizmet veya şehir ara"
        accessibilityLabel="İşletme ara"
        autoCorrect={false}
        returnKeyType="search"
        right={search ? <IconButton plain icon={X} label="Aramayı temizle" color={colors.textMuted} onPress={() => setSearch('')} /> : undefined}
      />

      {next && !filtering ? (
        <NextAppointmentCard
          date={next.appointmentDate}
          businessName={next.businessName}
          detail={[formatTime(next.startHour), next.serviceName, next.employeeName].filter(Boolean).join(' · ')}
          status={next.status}
          onPress={() => router.navigate('/(customer)/(tabs)/appointments')}
        />
      ) : null}

      <ChipScroller>
        <Chip label="Tümü" selected={!sectorId} onPress={() => setSectorId(undefined)} />
        {sectors.map((s) => (
          <Chip key={s.no} label={s.name} selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
        ))}
      </ChipScroller>

      <Section
        title={location.coords ? 'Yakınındaki işletmeler' : 'İşletmeler'}
        right={
          filtering ? (
            <TextLink
              title="Tümü"
              onPress={() => {
                setSearch('');
                setSectorId(undefined);
              }}
            />
          ) : location.coords ? undefined : (
            <TextLink
              icon={Navigation}
              title={location.status === 'loading' ? 'Konum alınıyor…' : location.status === 'denied' ? 'Konum izni yok' : 'Yakınımdakiler'}
              onPress={() => void location.request()}
            />
          )
        }>
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : !data?.length ? (
          error ? null : <EmptyState message="İşletme bulunamadı. Farklı bir arama ya da kategori deneyin." />
        ) : (
          data.map((b) => <BusinessListCard key={b.no} business={b} onToggleFavorite={onToggle} />)
        )}

        <Pressable onPress={openMap} accessibilityRole="button" style={({ pressed }) => [styles.map, { borderColor: colors.placeholder }, pressed && { opacity: 0.6 }]}>
          <Icon icon={MapPin} color={colors.accent} />
          <View style={styles.fill}>
            <AppText variant="cardTitle">Haritada keşfet</AppText>
            <AppText variant="caption" color={colors.textMuted}>
              Çevrendeki işletmeleri harita üzerinde gör
            </AppText>
          </View>
        </Pressable>
      </Section>
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.lg },
  top: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing.sm },
  map: { minHeight: 68, flexDirection: 'row', alignItems: 'center', gap: spacing.sm, borderWidth: 1, borderStyle: 'dashed', borderRadius: radius.card, paddingHorizontal: spacing.md, paddingVertical: spacing.sm },
});
