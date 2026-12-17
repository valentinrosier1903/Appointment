import { router } from 'expo-router';
import { ChevronRight, Plus, TriangleAlert } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { api } from '@/api';
import { AppText, Button, DashedButton, EmptyState, ErrorBanner, Icon, ListGroup, ListRow, LoadingView, Screen, ScreenHeader } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { formatDuration, formatPrice } from '@/utils/format';

const addService = () => router.push('/service-form');

export default function ServicesScreen() {
  const { colors } = useTheme();
  const { data, loading, error, refreshing, refresh } = useApi(() => api.myBusiness.services());
  const employees = useApi(() => api.myBusiness.employees());

  // Çalışan tanımlıysa randevular çalışanlara atanır: hizmeti veren çalışan yoksa o hizmete saat çıkmaz.
  // (Hizmet listesi boş olan çalışan tüm hizmetleri verir.)
  const staff = employees.data ?? [];
  const hasNoStaff = (serviceId: number) =>
    staff.length > 0 && !staff.some((e) => e.serviceIds.length === 0 || e.serviceIds.includes(serviceId));

  return (
    <Screen
      refreshing={refreshing}
      onRefresh={() => {
        void refresh();
        void employees.refresh();
      }}>
      <ScreenHeader
        title="Hizmetler"
        subtitle={data?.length ? `${data.length} hizmet` : 'Sunduğunuz hizmetler ve fiyatlar'}
        right={<Button size="sm" icon={Plus} title="Hizmet" onPress={addService} />}
      />
      <View style={styles.content}>
        {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
        {loading ? (
          <LoadingView />
        ) : !data?.length ? (
          error ? null : <EmptyState message="Müşterilerin randevu alabilmesi için en az bir hizmet ekleyin." actionLabel="Hizmet ekle" onAction={addService} />
        ) : (
          <>
            <ListGroup>
              {data.map((s) => (
                <ListRow
                  key={s.no}
                  title={s.name}
                  subtitle={[formatDuration(s.duration), s.description].filter(Boolean).join(' · ')}
                  onPress={() => router.push({ pathname: '/service-form', params: { id: s.no } })}
                  right={
                    <View style={styles.price}>
                      <AppText variant="rowPrice">{formatPrice(s.price)}</AppText>
                      <Icon icon={ChevronRight} color={colors.textMuted} />
                    </View>
                  }>
                  {hasNoStaff(s.no) ? (
                    <View style={styles.warning}>
                      <Icon icon={TriangleAlert} size={16} color={colors.warningText} />
                      <AppText variant="note" color={colors.warningText} style={styles.fill}>
                        Bu hizmeti veren çalışan yok; müşteriler randevu alamaz. Ekip sekmesinden bir çalışana ekleyin.
                      </AppText>
                    </View>
                  ) : null}
                </ListRow>
              ))}
            </ListGroup>
            <DashedButton icon={Plus} title="Yeni hizmet ekle" onPress={addService} />
          </>
        )}
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.md },
  price: { flexDirection: 'row', alignItems: 'center', gap: spacing.xxs },
  warning: { flexDirection: 'row', gap: 6, marginTop: 6 },
});
