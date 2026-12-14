import { Ionicons } from '@expo/vector-icons';
import { router } from 'expo-router';
import { View } from 'react-native';

import { api } from '@/api';
import { AppText, Button, Card, EmptyState, ErrorBanner, IconButton, LoadingView, Row, Screen } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';
import { formatDuration, formatPrice } from '@/utils/format';

export default function ServicesScreen() {
  const c = useTheme();
  const { data, loading, error, refreshing, refresh } = useApi(() => api.myBusiness.services());

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <Row style={{ justifyContent: 'space-between', marginBottom: Spacing.lg }}>
        <AppText variant="title">Hizmetler</AppText>
        <IconButton icon="add-circle" onPress={() => router.push('/service-form')} />
      </Row>

      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : !data?.length ? (
        <EmptyState
          icon="pricetags-outline"
          title="Henüz hizmet eklemediniz"
          message="Müşterilerin randevu alabilmesi için en az bir hizmet ekleyin."
          action={<Button title="Hizmet ekle" icon="add" onPress={() => router.push('/service-form')} />}
        />
      ) : (
        data.map((s) => (
          <Card key={s.no} style={{ marginBottom: Spacing.sm }} onPress={() => router.push({ pathname: '/service-form', params: { id: s.no } })}>
            <Row>
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }}>{s.name}</AppText>
                {s.description ? (
                  <AppText variant="caption" numberOfLines={2}>
                    {s.description}
                  </AppText>
                ) : null}
                <Row gap={Spacing.md} style={{ marginTop: 6 }}>
                  <Row gap={4}>
                    <Ionicons name="time-outline" size={14} color={c.textSecondary} />
                    <AppText variant="caption">{formatDuration(s.duration)}</AppText>
                  </Row>
                  <AppText variant="caption" color={c.primary} style={{ fontWeight: '700' }}>
                    {formatPrice(s.price)}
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
