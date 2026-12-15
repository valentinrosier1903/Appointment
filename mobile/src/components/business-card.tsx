import { Ionicons } from '@expo/vector-icons';
import { router } from 'expo-router';
import { Pressable, View } from 'react-native';

import { api, type BusinessSummary } from '@/api';
import { Spacing } from '@/constants/theme';
import { errorMessage } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { formatPrice } from '@/utils/format';
import { formatDistance, sectorIcon } from '@/utils/sector';
import { AppText, Avatar, Card, notify, Pill, Row } from './ui';

export function openBusiness(id: number) {
  router.push({ pathname: '/business/[id]', params: { id } });
}

/** Favori kalp butonu. */
export function FavoriteButton({ active, onPress, size = 22, light }: { active: boolean; onPress: () => void; size?: number; light?: boolean }) {
  const c = useTheme();
  return (
    <Pressable
      onPress={onPress}
      hitSlop={10}
      accessibilityRole="button"
      accessibilityLabel={active ? 'Favorilerden çıkar' : 'Favorilere ekle'}
      style={({ pressed }) => ({
        width: size + 16,
        height: size + 16,
        borderRadius: (size + 16) / 2,
        alignItems: 'center',
        justifyContent: 'center',
        backgroundColor: light ? 'rgba(255,255,255,0.18)' : active ? c.heartSoft : c.muted,
        opacity: pressed ? 0.6 : 1,
      })}>
      <Ionicons name={active ? 'heart' : 'heart-outline'} size={size} color={active ? (light ? '#FFFFFF' : c.heart) : light ? '#FFFFFF' : c.textSecondary} />
    </Pressable>
  );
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

export function BusinessCard({ business: b, onToggleFavorite }: { business: BusinessSummary; onToggleFavorite?: (b: BusinessSummary) => void }) {
  const c = useTheme();
  const distance = formatDistance(b.distanceKm);
  return (
    <Card style={{ marginBottom: Spacing.md }} onPress={() => openBusiness(b.no)}>
      <Row gap={Spacing.md} style={{ alignItems: 'flex-start' }}>
        <Avatar name={b.name} size={56} />
        <View style={{ flex: 1, gap: 3 }}>
          <AppText style={{ fontWeight: '700', fontSize: 17 }} numberOfLines={1}>
            {b.name}
          </AppText>
          <Row gap={5}>
            <Ionicons name={sectorIcon(b.sectorName)} size={14} color={c.textSecondary} />
            <AppText variant="caption" numberOfLines={1} style={{ flex: 1 }}>
              {[b.sectorName, b.city].filter(Boolean).join(' · ')}
            </AppText>
          </Row>
          <Row gap={8} style={{ marginTop: 6 }}>
            {distance ? <Pill icon="navigate" label={distance} /> : null}
            <AppText variant="caption" numberOfLines={1} style={{ flex: 1, fontSize: 13, fontWeight: '600' }}>
              {b.serviceCount > 0 ? `${b.serviceCount} hizmet · ${formatPrice(b.minPrice ?? 0)}+` : 'Henüz hizmet yok'}
            </AppText>
          </Row>
        </View>
        {onToggleFavorite ? <FavoriteButton active={b.isFavorite} onPress={() => onToggleFavorite(b)} /> : null}
      </Row>
    </Card>
  );
}
