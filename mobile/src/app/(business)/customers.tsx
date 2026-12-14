import { Linking, View } from 'react-native';

import { api } from '@/api';
import { AppText, Avatar, Card, EmptyState, ErrorBanner, IconButton, LoadingView, Row, Screen } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';

export default function CustomersScreen() {
  const { data, loading, error, refresh, refreshing } = useApi(() => api.myBusiness.customers());

  return (
    <Screen edges={[]} refreshing={refreshing} onRefresh={refresh}>
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : !data?.length ? (
        <EmptyState icon="people-circle-outline" title="Henüz müşteri yok" message="Randevu alan müşterileriniz burada listelenir." />
      ) : (
        data.map((cu) => (
          <Card key={cu.no} style={{ marginBottom: Spacing.sm }}>
            <Row gap={Spacing.md}>
              <Avatar name={cu.name} />
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }}>{cu.name}</AppText>
                <AppText variant="caption">{cu.mobileNo}</AppText>
                <AppText variant="caption">{cu.email}</AppText>
              </View>
              <IconButton icon="call-outline" onPress={() => Linking.openURL(`tel:${cu.mobileNo}`)} />
            </Row>
          </Card>
        ))
      )}
    </Screen>
  );
}
