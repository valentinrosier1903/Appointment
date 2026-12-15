import { router } from 'expo-router';

import { api, type BusinessSummary } from '@/api';
import { BusinessCard, toggleFavorite } from '@/components/business-card';
import { Button, EmptyState, ErrorBanner, Hero, LoadingView, Screen } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { useUserLocation } from '@/hooks/use-location';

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
    <Screen
      refreshing={refreshing}
      onRefresh={refresh}
      hero={<Hero title="Favorilerim" subtitle={count ? `${count} kayıtlı işletme · tek dokunuşla randevu alın` : 'Sık gittiğiniz işletmeler burada durur'} />}>
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : count === 0 ? (
        <EmptyState
          icon="heart-outline"
          title="Henüz favoriniz yok"
          message="Bir işletmenin kartındaki kalbe dokunarak favorilerinize ekleyin; bir dahaki sefere aramanıza gerek kalmaz."
          action={<Button title="İşletmeleri keşfet" icon="compass-outline" onPress={() => router.navigate('/(customer)/(tabs)')} />}
        />
      ) : (
        data!.map((b) => <BusinessCard key={b.no} business={b} onToggleFavorite={onToggle} />)
      )}
    </Screen>
  );
}
