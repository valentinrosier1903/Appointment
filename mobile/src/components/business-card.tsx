import { router } from 'expo-router';

import { api, type BusinessSummary } from '@/api';
import { errorMessage } from '@/hooks/use-api';
import { formatPrice } from '@/utils/format';
import { formatDistance } from '@/utils/sector';
import { BusinessCard, notify } from './ui';

export function openBusiness(id: number) {
  router.push({ pathname: '/business/[id]', params: { id } });
}

/**
 * Favori durumunu iyimser günceller; istek başarısız olursa geri alır.
 * `apply` listedeki ilgili kaydı yeni değerle değiştirmelidir.
 */
export async function toggleFavorite(business: { no: number; isFavorite: boolean }, apply: (isFavorite: boolean) => void) {
  const next = !business.isFavorite;
  apply(next);
  try {
    if (next) await api.favorites.add(business.no);
    else await api.favorites.remove(business.no);
  } catch (e) {
    apply(!next);
    notify('Favori güncellenemedi', errorMessage(e));
  }
}

/** API'deki işletme özetini yeni tasarımdaki karta bağlar. */
export function BusinessListCard({
  business: b,
  onToggleFavorite,
  selected,
  onPress = () => openBusiness(b.no),
}: {
  business: BusinessSummary;
  onToggleFavorite?: (b: BusinessSummary) => void;
  /** Haritada seçili: ikinci dokunuş işletmeyi açar. */
  selected?: boolean;
  onPress?: () => void;
}) {
  const hasServices = b.serviceCount > 0;
  return (
    <BusinessCard
      name={b.name}
      meta={[b.sectorName, b.city, formatDistance(b.distanceKm), hasServices ? null : 'Henüz hizmet yok'].filter(Boolean).join(' · ')}
      selected={selected}
      highlight={selected ? 'Randevu için tekrar dokunun' : hasServices ? `${b.serviceCount} hizmet · ${formatPrice(b.minPrice ?? 0)}'den` : undefined}
      isFavorite={b.isFavorite}
      onPress={onPress}
      onToggleFavorite={onToggleFavorite ? () => onToggleFavorite(b) : undefined}
    />
  );
}
