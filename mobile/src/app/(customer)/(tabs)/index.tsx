import { Ionicons } from '@expo/vector-icons';
import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { Pressable, ScrollView, StyleSheet, TextInput, View } from 'react-native';

import { api, type BusinessSummary, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { BusinessCard, openBusiness, toggleFavorite } from '@/components/business-card';
import { AppText, Avatar, Chip, ChipScroller, EmptyState, ErrorBanner, Hero, HeroButton, LoadingView, Screen, SectionHeader } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useUserLocation } from '@/hooks/use-location';
import { useTheme } from '@/hooks/use-theme';
import { sectorIcon } from '@/utils/sector';

export default function ExploreScreen() {
  const c = useTheme();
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
  const favorites = useApi(() => api.favorites.list(), []);

  function onToggle(b: BusinessSummary) {
    void toggleFavorite(b, (isFavorite) => {
      setData((list) => list?.map((x) => (x.no === b.no ? { ...x, isFavorite } : x)));
      favorites.setData((list) => (isFavorite ? [...(list ?? []).filter((x) => x.no !== b.no), { ...b, isFavorite }] : list?.filter((x) => x.no !== b.no)));
    });
  }

  const filtering = !!debounced || !!sectorId;

  return (
    <Screen
      refreshing={refreshing}
      onRefresh={() => {
        void refresh();
        void favorites.reload();
      }}
      hero={
        <Hero
          eyebrow={`Merhaba ${user?.name.split(' ')[0] ?? ''} 👋`}
          title="Ne için randevu alalım?"
          right={<HeroButton icon="map-outline" label="Haritada gör" onPress={() => router.navigate('/(customer)/(tabs)/map')} />}>
          <View style={styles.search}>
            <Ionicons name="search" size={18} color="#64748B" />
            <TextInput
              value={search}
              onChangeText={setSearch}
              placeholder="İşletme, hizmet veya şehir ara"
              placeholderTextColor="#94A3B8"
              autoCorrect={false}
              style={styles.searchInput}
            />
            {search ? (
              <Pressable onPress={() => setSearch('')} hitSlop={10} accessibilityLabel="Aramayı temizle">
                <Ionicons name="close-circle" size={18} color="#94A3B8" />
              </Pressable>
            ) : null}
          </View>
        </Hero>
      }>
      {!filtering && favorites.data?.length ? (
        <>
          <SectionHeader
            title="Favorilerim"
            action={
              <Pressable onPress={() => router.navigate('/(customer)/(tabs)/favorites')} hitSlop={8}>
                <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>
                  Tümü
                </AppText>
              </Pressable>
            }
          />
          <ScrollView horizontal showsHorizontalScrollIndicator={false} style={{ flexGrow: 0, marginHorizontal: -Spacing.lg }} contentContainerStyle={{ gap: Spacing.md, paddingHorizontal: Spacing.lg }}>
            {favorites.data.map((b) => (
              <Pressable key={b.no} onPress={() => openBusiness(b.no)} style={({ pressed }) => [{ width: 76, alignItems: 'center' }, pressed && { opacity: 0.7 }]}>
                <View>
                  <Avatar name={b.name} size={60} />
                  <View style={[styles.favBadge, { backgroundColor: c.card }]}>
                    <Ionicons name="heart" size={12} color={c.heart} />
                  </View>
                </View>
                <AppText variant="caption" numberOfLines={2} style={{ textAlign: 'center', marginTop: 6, fontSize: 12, fontWeight: '600' }} color={c.text}>
                  {b.name}
                </AppText>
              </Pressable>
            ))}
          </ScrollView>
        </>
      ) : null}

      <SectionHeader title="Kategoriler" />
      <ChipScroller>
        <Chip label="Tümü" icon="apps-outline" selected={!sectorId} onPress={() => setSectorId(undefined)} />
        {sectors.map((s) => (
          <Chip key={s.no} icon={sectorIcon(s.name)} label={s.name} selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
        ))}
      </ChipScroller>

      <SectionHeader
        title={location.coords ? 'Size en yakın işletmeler' : 'İşletmeler'}
        action={
          location.coords ? undefined : (
            <Pressable onPress={() => void location.request()} hitSlop={8} style={{ flexDirection: 'row', alignItems: 'center', gap: 4 }}>
              <Ionicons name="navigate-outline" size={14} color={c.primary} />
              <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>
                {location.status === 'loading' ? 'Konum alınıyor…' : location.status === 'denied' ? 'Konum izni yok' : 'Yakınımdakiler'}
              </AppText>
            </Pressable>
          )
        }
      />

      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : !data?.length ? (
        <EmptyState icon="storefront-outline" title="İşletme bulunamadı" message="Farklı bir arama ya da kategori deneyin." />
      ) : (
        data.map((b) => <BusinessCard key={b.no} business={b} onToggleFavorite={onToggle} />)
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  search: { flexDirection: 'row', alignItems: 'center', gap: 10, backgroundColor: '#FFFFFF', borderRadius: Radius.md, paddingHorizontal: Spacing.md, boxShadow: '0 8px 20px rgba(15, 23, 42, 0.18)' },
  searchInput: { flex: 1, fontSize: 16, color: '#0F172A', paddingVertical: 13, outlineWidth: 0 },
  favBadge: { position: 'absolute', right: -4, bottom: -4, width: 22, height: 22, borderRadius: 11, alignItems: 'center', justifyContent: 'center' },
});
