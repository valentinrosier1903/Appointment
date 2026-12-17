import { Info, LocateFixed } from 'lucide-react-native';
import { useEffect, useRef, useState } from 'react';
import { ScrollView, StyleSheet, View, type ScrollViewInstance } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { api, type BusinessSummary } from '@/api';
import { AppMap, type MapPoint } from '@/components/app-map';
import { BusinessListCard, openBusiness, toggleFavorite } from '@/components/business-card';
import { AppText, Card, Chip, ChipScroller, EmptyState, Icon, IconButton } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { useDragScroll } from '@/hooks/use-drag-scroll';
import { DEFAULT_CENTER, requestLocation, useUserLocation, type Coords } from '@/hooks/use-location';
import { radius, size, spacing, useTheme } from '@/theme';

const RADII = [2, 5, 10, 25, 50];
const CARD_WIDTH = 300;

export default function MapScreen() {
  const { colors } = useTheme();
  const location = useUserLocation();
  const [radiusKm, setRadiusKm] = useState(5);
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [focus, setFocus] = useState<Coords | null>(null);
  const carousel = useRef<ScrollViewInstance>(null);
  useDragScroll(carousel);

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
      carousel.current?.scrollTo({ x: index * (CARD_WIDTH + spacing.sm), animated: true });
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

  const floating = { boxShadow: `0 6px 20px ${colors.shadow}` };

  return (
    <View style={[styles.fill, { backgroundColor: colors.bg }]}>
      <AppMap
        center={focus ?? origin}
        radiusKm={focus ? Math.min(radiusKm, 2) : radiusKm}
        points={points}
        selectedId={selectedId}
        userLocation={location.coords}
        bottomInset={116}
        onSelect={(id) => {
          const b = list.find((x) => x.no === id);
          if (b) select(b, true);
        }}
      />

      <SafeAreaView edges={['top']} pointerEvents="box-none" style={styles.top}>
        <Card style={[styles.panel, floating]}>
          <View style={styles.row}>
            <View style={styles.fill}>
              <AppText variant="section" accessibilityRole="header">
                Yakınımdaki işletmeler
              </AppText>
              <AppText variant="caption" color={error ? colors.dangerText : colors.textMuted}>
                {loading ? 'Aranıyor…' : error ? error : `${radiusKm} km içinde ${list.length} işletme`}
              </AppText>
            </View>
            <IconButton icon={LocateFixed} color={colors.accent} label="Konumuma dön" onPress={recenter} />
          </View>
          <ChipScroller>
            {RADII.map((r) => (
              <Chip key={r} label={`${r} km`} selected={radiusKm === r} onPress={() => setRadiusKm(r)} />
            ))}
          </ChipScroller>
          {status ? (
            <View style={styles.status}>
              <Icon icon={Info} size={16} color={colors.warningText} />
              <AppText variant="small" color={colors.warningText} style={styles.fill}>
                {status}
              </AppText>
            </View>
          ) : null}
        </Card>
      </SafeAreaView>

      <View pointerEvents="box-none" style={styles.bottom}>
        {!loading && list.length === 0 ? (
          error ? null : (
            <View style={[styles.empty, { backgroundColor: colors.surface }, floating]}>
              <EmptyState message="Bu alanda konumu kayıtlı işletme yok. Mesafeyi büyütmeyi deneyin." />
            </View>
          )
        ) : (
          <ScrollView
            ref={carousel}
            horizontal
            showsHorizontalScrollIndicator={false}
            snapToInterval={CARD_WIDTH + spacing.sm}
            decelerationRate="fast"
            style={styles.carousel}
            contentContainerStyle={styles.cards}>
            {list.map((b) => {
              const selected = b.no === selectedId;
              return (
                <View key={b.no} style={[styles.card, floating]}>
                  <BusinessListCard
                    business={b}
                    selected={selected}
                    onPress={() => (selected ? openBusiness(b.no) : select(b, false))}
                    onToggleFavorite={() => void toggleFavorite(b, (isFavorite) => setData((items) => items?.map((x) => (x.no === b.no ? { ...x, isFavorite } : x))))}
                  />
                </View>
              );
            })}
          </ScrollView>
        )}
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  status: { flexDirection: 'row', alignItems: 'center', gap: 6 },
  top: { position: 'absolute', top: 0, left: 0, right: 0, padding: spacing.sm },
  // Yatay boşluk ChipScroller'ın kenardan kenara kayması için 20.
  panel: { paddingHorizontal: spacing.lg, gap: spacing.sm, overflow: 'hidden', width: '100%', maxWidth: size.maxContent, alignSelf: 'center' },
  bottom: { position: 'absolute', left: 0, right: 0, bottom: spacing.sm },
  carousel: { flexGrow: 0 },
  cards: { gap: spacing.sm, paddingHorizontal: spacing.lg, paddingVertical: spacing.xs },
  card: { width: CARD_WIDTH, borderRadius: radius.card },
  empty: { marginHorizontal: spacing.lg, borderRadius: radius.card },
});
