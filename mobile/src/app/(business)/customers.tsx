import { Phone } from 'lucide-react-native';
import { Linking, StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Avatar, EmptyState, ErrorBanner, IconButton, ListGroup, LoadingView, Screen, ScreenHeader } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { goBack } from '@/utils/links';
import { formatPhone } from '@/utils/phone';

export default function CustomersScreen() {
  const { colors } = useTheme();
  const { data, loading, error, refresh, refreshing } = useApi(() => api.myBusiness.customers());

  return (
    <Screen refreshing={refreshing} onRefresh={refresh}>
      <ScreenHeader small title="Müşteriler" subtitle={data?.length ? `${data.length} müşteri` : undefined} onBack={goBack} />
      {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      {loading ? (
        <LoadingView />
      ) : !data?.length ? (
        error ? null : <EmptyState message="Henüz müşteri yok. Randevu alan müşterileriniz burada listelenir." />
      ) : (
        <ListGroup>
          {data.map((cu) => (
            <View key={cu.no} style={styles.row}>
              <Avatar name={cu.name} size={48} />
              <View style={styles.fill}>
                <AppText variant="cardTitle">{cu.name}</AppText>
                {cu.mobileNo ? (
                  <AppText variant="caption" color={colors.textMuted}>
                    {formatPhone(cu.phoneCountryCode, cu.mobileNo)}
                  </AppText>
                ) : null}
                <AppText variant="caption" color={colors.textMuted} numberOfLines={1}>
                  {cu.email}
                </AppText>
              </View>
              {cu.mobileNo ? <IconButton icon={Phone} label={`${cu.name}: ara`} onPress={() => void Linking.openURL(`tel:${cu.phoneCountryCode}${cu.mobileNo}`)} /> : null}
            </View>
          ))}
        </ListGroup>
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: spacing.sm },
});
