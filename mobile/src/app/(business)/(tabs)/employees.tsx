import { Ionicons } from '@expo/vector-icons';
import { router } from 'expo-router';
import { View } from 'react-native';

import { api } from '@/api';
import { AppText, Avatar, Button, Card, EmptyState, ErrorBanner, IconButton, LoadingView, Row, Screen } from '@/components/ui';
import { Spacing } from '@/constants/theme';
import { useApi } from '@/hooks/use-api';
import { useTheme } from '@/hooks/use-theme';

export default function EmployeesScreen() {
  const c = useTheme();
  const employees = useApi(() => api.myBusiness.employees());
  const services = useApi(() => api.myBusiness.services());
  const serviceName = (id: number) => services.data?.find((s) => s.no === id)?.name;

  return (
    <Screen refreshing={employees.refreshing} onRefresh={employees.refresh}>
      <Row style={{ justifyContent: 'space-between', marginBottom: Spacing.sm }}>
        <AppText variant="title">Ekip</AppText>
        <IconButton icon="person-add" onPress={() => router.push('/employee-form')} />
      </Row>
      <AppText variant="caption" style={{ marginBottom: Spacing.lg }}>
        Çalışan eklediğinizde aynı saate birden fazla randevu alabilirsiniz. Çalışanı olmayan işletmeler aynı anda tek randevu alır.
      </AppText>

      {employees.error ? <ErrorBanner message={employees.error} onRetry={employees.refresh} /> : null}
      {employees.loading ? (
        <LoadingView />
      ) : !employees.data?.length ? (
        <EmptyState
          icon="people-outline"
          title="Henüz çalışan yok"
          action={<Button title="Çalışan ekle" icon="person-add-outline" onPress={() => router.push('/employee-form')} />}
        />
      ) : (
        employees.data.map((e) => (
          <Card key={e.no} style={{ marginBottom: Spacing.sm }} onPress={() => router.push({ pathname: '/employee-form', params: { id: e.no } })}>
            <Row gap={Spacing.md}>
              <Avatar name={e.fullName} />
              <View style={{ flex: 1 }}>
                <AppText style={{ fontWeight: '700' }}>{e.fullName}</AppText>
                <AppText variant="caption" numberOfLines={1}>
                  {e.serviceIds.length === 0 ? 'Tüm hizmetler' : e.serviceIds.map(serviceName).filter(Boolean).join(', ')}
                </AppText>
                {e.mobileNo ? <AppText variant="caption">{e.mobileNo}</AppText> : null}
              </View>
              <Ionicons name="chevron-forward" size={18} color={c.textSecondary} />
            </Row>
          </Card>
        ))
      )}
    </Screen>
  );
}
