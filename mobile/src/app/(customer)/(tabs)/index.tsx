import { Ionicons } from '@expo/vector-icons';
import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { View } from 'react-native';

import { api, type Sector } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { AppText, Avatar, Card, Chip, ChipScroller, EmptyState, ErrorBanner, LoadingView, Row, Screen, TextField } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { formatPrice } from '@/utils/format';

export default function ExploreScreen() {
  const c = useTheme();
  const { user } = useAuth();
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

  const { data, loading, error, refreshing, refresh } = useApi(
    () => api.businesses.search({ search: debounced || undefined, sectorId }),
    [debounced, sectorId],
  );

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <AppText variant="caption">Merhaba {user?.name.split(' ')[0]} 👋</AppText>
      <AppText variant="title" style={{ marginBottom: Spacing.lg }}>
        Ne için randevu alalım?
      </AppText>

      <TextField icon="search" placeholder="İşletme veya hizmet ara" value={search} onChangeText={setSearch} autoCorrect={false} />

      <ChipScroller>
        <Chip label="Tümü" selected={!sectorId} onPress={() => setSectorId(undefined)} />
        {sectors.map((s) => (
          <Chip key={s.no} label={s.name} selected={sectorId === s.no} onPress={() => setSectorId(s.no)} />
        ))}
      </ChipScroller>
      <View style={{ height: Spacing.lg }} />

      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : !data?.length ? (
        <EmptyState icon="storefront-outline" title="İşletme bulunamadı" message="Farklı bir arama ya da kategori deneyin." />
      ) : (
        data.map((b) => (
          <Card key={b.no} style={{ marginBottom: Spacing.md }} onPress={() => router.push({ pathname: '/business/[id]', params: { id: b.no } })}>
            <Row gap={Spacing.md}>
              <Avatar name={b.name} size={52} />
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }} numberOfLines={1}>
                  {b.name}
                </AppText>
                <AppText variant="caption" numberOfLines={1}>
                  {[b.sectorName, b.city].filter(Boolean).join(' · ')}
                </AppText>
                <Row gap={4} style={{ marginTop: 4 }}>
                  <Ionicons name="pricetag-outline" size={13} color={c.primary} />
                  <AppText variant="caption" color={c.primary}>
                    {b.serviceCount > 0 ? `${b.serviceCount} hizmet · ${formatPrice(b.minPrice ?? 0)}'den başlayan` : 'Henüz hizmet eklenmedi'}
                  </AppText>
                </Row>
              </View>
              <Ionicons name="chevron-forward" size={18} color={c.textSecondary} />
            </Row>
          </Card>
        ))
      )}
    </Screen>
  );
}
