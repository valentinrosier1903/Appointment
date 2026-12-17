import { router } from 'expo-router';
import { BookUser, Phone, Search, UserPlus } from 'lucide-react-native';
import { useState } from 'react';
import { FlatList, Linking, Pressable, RefreshControl, StyleSheet, View } from 'react-native';

import { api, type BusinessCustomer } from '@/api';
import { AppText, Avatar, Button, EmptyState, ErrorBanner, GroupedRow, IconButton, LoadingView, Screen, ScreenHeader, TextField } from '@/components/ui';
import { useApi } from '@/hooks/use-api';
import { spacing, useTheme } from '@/theme';
import { goBack } from '@/utils/links';
import { formatPhone } from '@/utils/phone';
import { searchPeople } from '@/utils/text';

export default function CustomersScreen() {
  const { colors } = useTheme();
  const { data, loading, error, refresh, refreshing } = useApi(() => api.myBusiness.customers());
  const [query, setQuery] = useState('');
  const list = searchPeople(data ?? [], query);

  return (
    <Screen scroll={false} contentStyle={styles.screen}>
      <FlatList
        data={list}
        keyExtractor={(c) => (c.recordNo ? `r${c.recordNo}` : `c${c.customerNo}`)}
        showsVerticalScrollIndicator={false}
        keyboardShouldPersistTaps="handled"
        contentContainerStyle={styles.list}
        refreshControl={
          <RefreshControl refreshing={refreshing} onRefresh={refresh} tintColor={colors.accent} colors={[colors.accent]} progressBackgroundColor={colors.surface} />
        }
        ListHeaderComponent={
          <View style={styles.header}>
            <View style={styles.title}>
              <ScreenHeader small title="Müşteriler" subtitle={data?.length ? `${data.length} müşteri` : undefined} onBack={goBack} />
            </View>
            <View style={styles.actions}>
              <Button size="sm" icon={UserPlus} title="Müşteri ekle" style={styles.fill} onPress={() => router.push('/customer-form')} />
              <Button size="sm" variant="secondary" icon={BookUser} title="Rehberden ekle" style={styles.fill} onPress={() => router.push('/contacts-import')} />
            </View>
            {data?.length ? (
              <TextField icon={Search} value={query} onChangeText={setQuery} placeholder="Ad veya telefon ara" accessibilityLabel="Ad veya telefon ara" autoCorrect={false} />
            ) : null}
            {error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
          </View>
        }
        ListEmptyComponent={
          loading ? (
            <LoadingView />
          ) : error ? undefined : data?.length ? (
            <EmptyState message="Aramanızla eşleşen müşteri yok." actionLabel="Aramayı temizle" onAction={() => setQuery('')} />
          ) : (
            <EmptyState message="Henüz müşteri yok. Müşterilerinizi ekleyin; uygulamadan randevu alanlar da burada listelenir." />
          )
        }
        renderItem={({ item, index }) => (
          <GroupedRow first={index === 0} last={index === list.length - 1}>
            <CustomerRow customer={item} />
          </GroupedRow>
        )}
      />
    </Screen>
  );
}

function CustomerRow({ customer: c }: { customer: BusinessCustomer }) {
  const { colors } = useTheme();
  const editable = c.recordNo != null;
  const detail = [c.appointmentCount ? `${c.appointmentCount} randevu` : null, c.notes || c.email].filter(Boolean).join(' · ');
  return (
    <View style={styles.row}>
      <Pressable
        onPress={() => router.push({ pathname: '/customer-form', params: { id: c.recordNo! } })}
        disabled={!editable}
        accessibilityRole={editable ? 'button' : undefined}
        accessibilityHint={editable ? 'Müşteriyi düzenler' : undefined}
        style={({ pressed }) => [styles.person, pressed && { opacity: 0.6 }]}>
        <Avatar name={c.name} size={48} />
        <View style={styles.fill}>
          <AppText variant="cardTitle" numberOfLines={1}>
            {c.name}
          </AppText>
          {[c.mobileNo ? formatPhone(c.phoneCountryCode, c.mobileNo) : null, detail].filter(Boolean).map((line) => (
            <AppText key={line} variant="caption" color={colors.textMuted} numberOfLines={1}>
              {line}
            </AppText>
          ))}
        </View>
      </Pressable>
      {c.mobileNo ? <IconButton icon={Phone} label={`${c.name}: ara`} onPress={() => void Linking.openURL(`tel:${c.phoneCountryCode}${c.mobileNo}`)} /> : null}
    </View>
  );
}

const styles = StyleSheet.create({
  fill: { flex: 1 },
  screen: { paddingBottom: 0 },
  list: { paddingBottom: spacing.xl },
  header: { gap: spacing.sm, marginBottom: spacing.md },
  title: { marginBottom: -spacing.xs },
  actions: { flexDirection: 'row', gap: spacing.xs },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: spacing.sm },
  person: { flex: 1, flexDirection: 'row', alignItems: 'center', gap: spacing.sm },
});
