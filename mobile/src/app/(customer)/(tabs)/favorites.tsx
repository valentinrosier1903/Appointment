import { router } from 'expo-router';
import { StyleSheet, View } from 'react-native';

import { api, type BusinessSummary } from '@/api';
import { BusinessListCard, toggleFavorite } from '@/components/business-card';
import { EmptyState, ErrorBanner, LoadingView, Screen, ScreenHeader } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { useUserLocation } from '@/hooks/use-location';
import { spacing } from '@/theme';

export default function FavoritesScreen() {
  const { coords } = useUserLocation();
  const lat = coords?.latitude;
  const lng = coords?.longitude;
  const { data, loading, error, refreshing, refresh, setData, reload } = useApi(
    () => api.favorites.list(lat !== undefined && lng !== undefined ? { latitude: lat, longitude: lng } : undefined),
    [lat, lng],
  );

  function onToggle(b: BusinessSummary) {
    // Favoriden çıkarılan kart listeden kalkar; istek başarısız olursa liste yeniden yüklenir.
    void toggleFavorite(b, (isFavorite) => {
      if (isFavorite) void reload();
      else setData((list) => list?.filter((x) => x.no !== b.no));
    });
  }

  const count = data?.length ?? 0;

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader title="Favoriler" subtitle={count ? `${count} kayıtlı işletme` : 'Sık gittiğiniz işletmeler burada durur'} />
      <View style={styles.list}>
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : count === 0 ? (
          error ? null : <EmptyState message="Beğendiğiniz işletmeleri kalple kaydedin." actionLabel="İşletmeleri keşfet" onAction={() => router.navigate('/(customer)/(tabs)')} />
        ) : (
          data!.map((b) => <BusinessListCard key={b.no} business={b} onToggleFavorite={onToggle} />)
        )}
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  list: { gap: spacing.sm },
});
