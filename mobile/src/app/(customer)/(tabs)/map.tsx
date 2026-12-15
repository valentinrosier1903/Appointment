import { Ionicons } from '@expo/vector-icons';
import { useEffect, useRef, useState } from 'react';
import { Pressable, ScrollView, StyleSheet, View, type ScrollViewInstance } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { api, type BusinessSummary } from '@/api';
import { AppMap, type MapPoint } from '@/components/app-map';
import { FavoriteButton, openBusiness, toggleFavorite } from '@/components/business-card';
import { AppText, Avatar, Chip, ChipScroller, Pill, Row } from '@/components/ui';
import { Radius, Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { DEFAULT_CENTER, requestLocation, useUserLocation, type Coords } from '@/hooks/use-location';
import { useTheme } from '@/hooks/use-theme';
import { formatDistance, sectorIcon } from '@/utils/sector';

const RADII = [2, 5, 10, 25, 50];
const CARD_WIDTH = 270;

export default function MapScreen() {
  const c = useTheme();
  const location = useUserLocation();
  const [radiusKm, setRadiusKm] = useState(5);
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [focus, setFocus] = useState<Coords | null>(null);
  const carousel = useRef<ScrollViewInstance>(null);

  useEffect(() => {
    void requestLocation();
  }, []);

  const origin = location.coords ?? DEFAULT_CENTER;
  const { data, loading, error, setData } = useApi(
    () => api.businesses.search({ latitude: origin.latitude, longitude: origin.longitude, radiusKm, onlyWithLocation: true }),
    [origin.latitude, origin.longitude, radiusKm],
  );

  const list = (data ?? []).filter((b) => b.latitude != null && b.longitude != null);
  const points: MapPoint[] = list.map((b) => ({ id: b.no, latitude: b.latitude!, longitude: b.longitude!, title: b.name, subtitle: b.sectorName }));

  function select(b: BusinessSummary, fromMap: boolean) {
    setSelectedId(b.no);
    if (fromMap) {
      const index = list.findIndex((x) => x.no === b.no);
      carousel.current?.scrollTo({ x: index * (CARD_WIDTH + Spacing.md), animated: true });
    } else {
      setFocus({ latitude: b.latitude!, longitude: b.longitude! });
    }
  }

  function recenter() {
    setFocus(null);
    setSelectedId(null);
    void requestLocation();
  }

  const status =
    location.status === 'loading' && !location.coords
      ? 'Konumunuz alınıyor…'
      : location.status === 'denied'
        ? 'Konum izni verilmedi · İstanbul merkezi gösteriliyor'
        : location.status === 'error'
          ? 'Konum alınamadı · İstanbul merkezi gösteriliyor'
          : null;

  return (
    <View style={{ flex: 1, backgroundColor: c.background }}>
      <AppMap
        center={focus ?? origin}
        radiusKm={focus ? Math.min(radiusKm, 2) : radiusKm}
        points={points}
        selectedId={selectedId}
        userLocation={location.coords}
        bottomInset={132}
        onSelect={(id) => {
          const b = list.find((x) => x.no === id);
          if (b) select(b, true);
        }}
      />

      <SafeAreaView edges={['top']} pointerEvents="box-none" style={styles.top}>
        <View style={[styles.panel, { backgroundColor: c.card, borderColor: c.border, boxShadow: `0 6px 20px ${c.shadow}` }]}>
          <Row style={{ justifyContent: 'space-between', marginBottom: Spacing.sm }}>
            <View style={{ flex: 1 }}>
              <AppText variant="heading">Yakınımdaki işletmeler</AppText>
              <AppText variant="caption">
                {loading ? 'Aranıyor…' : error ? error : `${radiusKm} km içinde ${list.length} işletme`}
              </AppText>
            </View>
            <Pressable
              onPress={recenter}
              accessibilityLabel="Konumuma dön"
              style={({ pressed }) => [styles.locate, { backgroundColor: c.primarySoft }, pressed && { opacity: 0.7 }]}>
              <Ionicons name="locate" size={20} color={c.primary} />
            </Pressable>
          </Row>
          <ChipScroller>
            {RADII.map((r) => (
              <Chip key={r} label={`${r} km`} selected={radiusKm === r} onPress={() => setRadiusKm(r)} />
            ))}
          </ChipScroller>
          {status ? (
            <Row gap={6} style={{ marginTop: Spacing.sm }}>
              <Ionicons name="information-circle-outline" size={14} color={c.warning} />
              <AppText variant="caption" color={c.warning} style={{ flex: 1, fontSize: 12 }}>
                {status}
              </AppText>
            </Row>
          ) : null}
        </View>
      </SafeAreaView>

      <View pointerEvents="box-none" style={styles.bottom}>
        {!loading && list.length === 0 ? (
          <View style={[styles.empty, { backgroundColor: c.card, borderColor: c.border }]}>
            <Ionicons name="map-outline" size={20} color={c.textSecondary} />
            <AppText variant="caption" style={{ flex: 1 }}>
              Bu alanda konumu kayıtlı işletme yok. Yarıçapı büyütmeyi deneyin.
            </AppText>
          </View>
        ) : (
          <ScrollView
            ref={carousel}
            horizontal
            showsHorizontalScrollIndicator={false}
            snapToInterval={CARD_WIDTH + Spacing.md}
            decelerationRate="fast"
            style={{ flexGrow: 0 }}
            contentContainerStyle={{ gap: Spacing.md, paddingHorizontal: Spacing.lg, paddingVertical: Spacing.sm }}>
            {list.map((b) => {
              const selected = b.no === selectedId;
              return (
                <Pressable
                  key={b.no}
                  onPress={() => (selected ? openBusiness(b.no) : select(b, false))}
                  style={[
                    styles.card,
                    { backgroundColor: c.card, borderColor: selected ? c.primary : c.border, borderWidth: selected ? 2 : StyleSheet.hairlineWidth, boxShadow: `0 6px 20px ${c.shadow}` },
                  ]}>
                  <Row gap={Spacing.md} style={{ alignItems: 'flex-start' }}>
                    <Avatar name={b.name} size={46} />
                    <View style={{ flex: 1, gap: 2 }}>
                      <AppText style={{ fontWeight: '700' }} numberOfLines={1}>
                        {b.name}
                      </AppText>
                      <Row gap={4}>
                        <Ionicons name={sectorIcon(b.sectorName)} size={13} color={c.textSecondary} />
                        <AppText variant="caption" numberOfLines={1} style={{ flex: 1, fontSize: 13 }}>
                          {[b.sectorName, b.city].filter(Boolean).join(' · ')}
                        </AppText>
                      </Row>
                    </View>
                    <FavoriteButton
                      size={18}
                      active={b.isFavorite}
                      onPress={() => void toggleFavorite(b, (isFavorite) => setData((items) => items?.map((x) => (x.no === b.no ? { ...x, isFavorite } : x))))}
                    />
                  </Row>
                  <Row style={{ justifyContent: 'space-between', marginTop: Spacing.sm }}>
                    {formatDistance(b.distanceKm) ? <Pill icon="navigate" label={formatDistance(b.distanceKm)!} /> : <View />}
                    <Pressable onPress={() => openBusiness(b.no)} hitSlop={8} style={{ flexDirection: 'row', alignItems: 'center', gap: 2 }}>
                      <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>
                        Randevu al
                      </AppText>
                      <Ionicons name="chevron-forward" size={14} color={c.primary} />
                    </Pressable>
                  </Row>
                </Pressable>
              );
            })}
          </ScrollView>
        )}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  top: { position: 'absolute', top: 0, left: 0, right: 0, padding: Spacing.md },
  panel: { borderRadius: Radius.lg, borderWidth: StyleSheet.hairlineWidth, padding: Spacing.md, marginTop: Spacing.sm },
  locate: { width: 42, height: 42, borderRadius: 21, alignItems: 'center', justifyContent: 'center' },
  bottom: { position: 'absolute', left: 0, right: 0, bottom: Spacing.sm },
  card: { width: CARD_WIDTH, borderRadius: Radius.lg, padding: Spacing.md },
  empty: { flexDirection: 'row', alignItems: 'center', gap: Spacing.sm, margin: Spacing.lg, padding: Spacing.md, borderRadius: Radius.lg, borderWidth: StyleSheet.hairlineWidth },
});
