import { router } from 'expo-router';
import { CalendarOff, Check, ChevronRight, Plus, Smartphone, UserPlus, X } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { api, type BusinessService, type Employee, type EmployeeAccess } from '@/api';
import {
  AppText,
  Avatar,
  Button,
  Card,
  DashedButton,
  EmptyState,
  ErrorBanner,
  Icon,
  InfoNote,
  LoadingView,
  Screen,
  ScreenHeader,
  Tag,
} from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';
import { formatDateMedium, formatTime } from '@/utils/format';

const ACCESS_LABEL: Record<EmployeeAccess, string> = {
  None: 'Hesaba bağlı değil',
  Invited: 'Davet bekliyor',
  Active: 'Hesaba bağlı',
};

const addEmployee = () => router.push('/employee-form');

export default function EmployeesScreen() {
  const employees = useApi(() => api.myBusiness.employees());
  const services = useApi(() => api.myBusiness.services());

  return (
    <Screen refreshing={employees.refreshing} onRefresh={employees.refresh}>
      <ScreenHeader
        title="Ekip"
        subtitle={employees.data && services.data ? `${employees.data.length} çalışan · ${services.data.length} hizmet` : 'Çalışanlarınız ve verdikleri hizmetler'}
        right={<Button size="sm" icon={Plus} title="Çalışan" onPress={addEmployee} />}
      />
      <View style={styles.content}>
        <InfoNote>Her çalışan aynı saatte ayrı randevu alabilir. Çalışanı olmayan işletme aynı anda tek randevu alır.</InfoNote>

        {employees.error ? <ErrorBanner message={employees.error} onRetry={employees.refresh} /> : null}
        {employees.loading ? (
          <LoadingView />
        ) : !employees.data?.length ? (
          employees.error ? null : <EmptyState message="Henüz çalışan yok" actionLabel="Çalışan ekle" onAction={addEmployee} />
        ) : (
          <>
            {employees.data.map((e) => (
              <EmployeeCard key={e.no} employee={e} services={services.data ?? []} />
            ))}
            <DashedButton icon={UserPlus} title="Yeni çalışan ekle" onPress={addEmployee} />
          </>
        )}
      </View>
    </Screen>
  );
}

function EmployeeCard({ employee: e, services }: { employee: Employee; services: BusinessService[] }) {
  const { colors } = useTheme();
  // Yüklenemezse izin satırı gösterilmez.
  const timeOffs = useApi(() => api.myBusiness.timeOffs(e.no), [e.no]);
  const off = [...(timeOffs.data ?? [])].sort((a, b) => (a.date + a.startHour).localeCompare(b.date + b.startHour))[0];
  const names = e.serviceIds.map((id) => services.find((s) => s.no === id)?.name).filter((n) => n !== undefined);

  return (
    <Card accessibilityLabel={`${e.fullName}, yüzde ${e.commissionRate.toLocaleString('tr-TR')} komisyon, düzenle`} onPress={() => router.push({ pathname: '/employee-form', params: { id: e.no } })} style={styles.card}>
      <View style={styles.row}>
        <Avatar name={e.fullName} size={52} />
        <View style={styles.fill}>
          <AppText variant="section">{e.fullName}</AppText>
          {e.mobileNo ? (
            <AppText variant="caption" color={colors.textMuted}>
              {e.mobileNo}
            </AppText>
          ) : null}
        </View>
        <Tag tone="neutral" label={e.isInTeam ? `%${e.commissionRate.toLocaleString('tr-TR')}` : 'Onay bekliyor'} />
      </View>

      <View style={styles.tags}>{e.serviceIds.length === 0 ? <Tag label="Tüm hizmetler" /> : names.map((name, i) => <Tag key={i} label={name} />)}</View>

      <View style={styles.permission}>
        <Icon icon={Smartphone} size={16} color={e.access === 'Active' ? colors.accent : colors.textMuted} />
        <AppText variant="caption" color={e.access === 'Active' ? colors.text : colors.textMuted}>
          {e.access === 'None' ? ACCESS_LABEL.None : `${ACCESS_LABEL[e.access]} · ${e.loginEmail}`}
        </AppText>
      </View>

      <View style={styles.permissions}>
        <AppText variant="label" color={colors.textSecondary}>
          Yetkiler
        </AppText>
        <Permission label="Tüm randevuları görebilir" granted={e.permission.appointmentsSee} />
        <Permission label="Kendi randevularını onaylayabilir" granted={e.permission.appointmentsManage} />
        <Permission label="Müşteri ekleyebilir" granted={e.permission.addedCustomer} />
        <Permission label="Kazanç ve kasayı görebilir" granted={e.permission.gainSee} />
      </View>

      {off ? (
        <View style={styles.row}>
          <View style={[styles.offIcon, { backgroundColor: colors.warningBg }]}>
            <Icon icon={CalendarOff} color={colors.warningText} />
          </View>
          <View style={styles.fill}>
            <AppText variant="cardTitle">{`${formatDateMedium(off.date)} · ${formatTime(off.startHour)}–${formatTime(off.endHour)}`}</AppText>
            <AppText variant="caption" color={colors.textMuted}>
              {off.note ? `İzinli · ${off.note}` : 'İzinli'}
            </AppText>
          </View>
        </View>
      ) : null}

      <View style={[styles.edit, { borderTopColor: colors.divider }]}>
        <AppText variant="buttonSm" color={colors.accent}>
          {e.access === 'None' ? 'Düzenle ve davet et' : 'Düzenle'}
        </AppText>
        <Icon icon={ChevronRight} size={16} color={colors.accent} />
      </View>
    </Card>
  );
}

function Permission({ label, granted }: { label: string; granted: boolean }) {
  const { colors } = useTheme();
  return (
    <View style={styles.permission}>
      <Icon icon={granted ? Check : X} size={16} strokeWidth={2.4} color={granted ? colors.accent : colors.textMuted} />
      <AppText variant="caption" color={granted ? colors.text : colors.textMuted}>
        {label}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  content: { gap: spacing.md },
  card: { gap: 14, paddingBottom: 0 },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
  tags: { flexDirection: 'row', flexWrap: 'wrap', gap: 6 },
  permissions: { gap: 6 },
  permission: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  offIcon: { width: 40, height: 40, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center' },
  edit: { minHeight: 44, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 2, borderTopWidth: 1, marginHorizontal: -spacing.md },
});
