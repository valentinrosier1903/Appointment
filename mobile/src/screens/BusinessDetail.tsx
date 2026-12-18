import { router } from 'expo-router';
import { ChevronDown, ChevronUp, Clock, Heart, Info, MapPin, Navigation, Phone, Share2 } from 'lucide-react-native';
import { useEffect, useState } from 'react';
import { Linking, Pressable, ScrollView, StyleSheet, View } from 'react-native';

import { api, type WorkHour } from '@/api';
import { useAuth } from '@/auth/auth-context';
import { toggleFavorite } from '@/components/business-card';
import {
  AppText,
  Avatar,
  BottomActionBar,
  Button,
  EmptyState,
  ErrorBanner,
  Icon,
  ListGroup,
  ListRow,
  LoadingView,
  notify,
  Screen,
  ScreenHeader,
  Section,
  ServiceRow,
  type LucideIcon,
} from '@/components/ui';
import { needsLink } from '@/components/preferences';
import { errorMessage, useApi } from '@/hooks/use-api';
import { radius, spacing, useTheme } from '@/theme';
import { dayName, formatDuration, formatPrice, formatTime } from '@/utils/format';
import { addressOf, directionsTarget, goBack, openDirections } from '@/utils/links';
import { pendingBusiness } from '@/utils/pending-business';
import { formatPhone } from '@/utils/phone';
import { shareBusiness } from '@/utils/share';
import { dayOfWeek, openStatus, summarizeHours, WEEK } from '@/utils/work-hours';

/** İşletme sayfası. Favori ve randevu müşteri hesabı ister; misafir girişe, işletme müşteri moduna yönlendirilir. */
export function BusinessDetail({ businessId }: { businessId: number }) {
  const { colors } = useTheme();
  const { user, switchRole } = useAuth();
  const isCustomer = user?.role === 'Customer';
  const { data: b, loading, error, refresh, refreshing, setData } = useApi(() => api.businesses.get(businessId), [businessId]);
  const [serviceId, setServiceId] = useState<number | null>(null);
  const [switching, setSwitching] = useState(false);

  useEffect(() => {
    if (user) pendingBusiness.set(null);
  }, [user]);

  if (!b) {
    return (
      <Screen>
        <ScreenHeader onBack={goBack} />
        {loading ? <LoadingView /> : error ? <ErrorBanner message={error} onRetry={refresh} /> : null}
      </Screen>
    );
  }

  const address = addressOf(b);
  const phone = formatPhone(b.phoneCountryCode, b.phoneNumber);
  const target = directionsTarget(b);
  const status = openStatus(b.workHours);
  const service = b.services.find((s) => s.no === serviceId);

  const onFavorite = () => void toggleFavorite(b, (isFavorite) => setData((x) => (x ? { ...x, isFavorite } : x)));

  function logIn() {
    pendingBusiness.set(businessId);
    router.replace('/login');
  }

  /** Rol değişince /i/<No> sayfası müşteri ekranına kendisi geçer. */
  async function becomeCustomer() {
    setSwitching(true);
    try {
      await switchRole();
    } catch (e) {
      setSwitching(false);
      if (needsLink(e)) router.push('/link-customer');
      else notify('Müşteri moduna geçilemedi', errorMessage(e));
    }
  }

  const footer = isCustomer ? (
    <BottomActionBar summary={service ? `1 hizmet · ${formatDuration(service.duration)}` : 'Hizmet seçin'} price={service ? formatPrice(service.price) : undefined}>
      <Button title="Saat seç" disabled={!service} onPress={() => service && router.push({ pathname: '/book', params: { businessId: b.no, serviceId: service.no } })} />
    </BottomActionBar>
  ) : !user ? (
    <BottomActionBar>
      <Button title="Giriş yapıp randevu al" onPress={logIn} />
    </BottomActionBar>
  ) : user.role === 'Business' && user.id !== b.no ? (
    <BottomActionBar>
      <Button title="Müşteri modunda randevu al" loading={switching} onPress={() => void becomeCustomer()} />
    </BottomActionBar>
  ) : undefined;

  return (
    <Screen
      contentStyle={styles.content}
      refreshing={refreshing}
      onRefresh={refresh}
      footer={footer}>
      <ScreenHeader
        onBack={goBack}
        actions={
          isCustomer
            ? [
                {
                  icon: Heart,
                  label: b.isFavorite ? 'Favorilerden çıkar' : 'Favorilere ekle',
                  filled: b.isFavorite,
                  color: b.isFavorite ? colors.favorite : undefined,
                  onPress: onFavorite,
                },
              ]
            : undefined
        }
      />

      <View style={styles.identity}>
        <Avatar name={b.name} size={72} shape="square" tone="accent" />
        <View style={styles.identityText}>
          <AppText variant="titleSm" accessibilityRole="header">
            {b.name}
          </AppText>
          <AppText variant="caption" color={colors.textMuted}>
            {[b.sectorName, b.info.city].filter(Boolean).join(' · ')}
          </AppText>
          {status ? (
            <View style={[styles.status, { backgroundColor: status.open ? colors.accentSoft : colors.neutralBg }]}>
              <AppText variant="badge" color={status.open ? colors.accentSoftText : colors.neutralText}>
                {status.label}
              </AppText>
            </View>
          ) : null}
        </View>
      </View>

      <View style={styles.actions}>
        <QuickAction icon={Phone} label="Ara" onPress={() => void Linking.openURL(`tel:${b.phoneCountryCode}${b.phoneNumber}`)} />
        <QuickAction icon={Navigation} label="Yol tarifi" disabled={!target} onPress={() => target && void openDirections(target)} />
        <QuickAction icon={Share2} label="Paylaş" onPress={() => void shareBusiness(b.no)} />
      </View>

      <Section title="Hizmetler">
        {b.services.length === 0 ? (
          <EmptyState message="Bu işletme henüz hizmet eklemedi." />
        ) : (
          <ListGroup>
            {b.services.map((s) => (
              <ServiceRow
                key={s.no}
                name={s.name}
                description={s.description}
                duration={s.duration}
                price={s.price}
                selected={s.no === serviceId}
                onPress={() => setServiceId((current) => (current === s.no ? null : s.no))}
              />
            ))}
          </ListGroup>
        )}
      </Section>

      {b.employees.length > 0 ? (
        <Section title="Ekip">
          <ScrollView horizontal showsHorizontalScrollIndicator={false} style={styles.team} contentContainerStyle={styles.teamContent}>
            {b.employees.map((e) => (
              <View key={e.no} style={styles.member}>
                <Avatar name={e.fullName} size={52} />
                <AppText variant="smallStrong" numberOfLines={1}>
                  {e.fullName}
                </AppText>
              </View>
            ))}
          </ScrollView>
        </Section>
      ) : null}

      <Section title="Konum ve saatler">
        <ListGroup>
          <ListRow icon={MapPin} title={address || 'Adres bilgisi eklenmemiş'} />
          <ListRow icon={Phone} title={phone} />
          {b.workHours.length > 0 ? <HoursRow hours={b.workHours} /> : null}
          {b.info.notes ? <ListRow icon={Info} title="İşletme notu" subtitle={b.info.notes} /> : null}
        </ListGroup>
      </Section>
    </Screen>
  );
}

function QuickAction({ icon, label, onPress, disabled }: { icon: LucideIcon; label: string; onPress: () => void; disabled?: boolean }) {
  const { colors } = useTheme();
  return (
    <Pressable
      onPress={onPress}
      disabled={disabled}
      accessibilityRole="button"
      accessibilityState={{ disabled: !!disabled }}
      style={({ pressed }) => [styles.action, { backgroundColor: disabled ? colors.disabledBg : colors.surface, borderColor: colors.border }, pressed && { opacity: 0.7 }]}>
      <Icon icon={icon} color={disabled ? colors.disabledText : colors.accent} />
      <AppText variant="label" color={disabled ? colors.disabledText : colors.text}>
        {label}
      </AppText>
    </Pressable>
  );
}

/** Kapalıyken özet, dokununca tüm günler. */
function HoursRow({ hours }: { hours: WorkHour[] }) {
  const { colors } = useTheme();
  const [open, setOpen] = useState(false);
  const today = dayOfWeek(new Date());
  return (
    <View>
      <ListRow
        icon={Clock}
        title={open ? 'Çalışma saatleri' : summarizeHours(hours)}
        onPress={() => setOpen((o) => !o)}
        right={<Icon icon={open ? ChevronUp : ChevronDown} color={colors.textMuted} />}
      />
      {open ? (
        <View style={styles.days}>
          {WEEK.map((day) => {
            const w = hours.find((x) => x.dayOfWeek === day);
            const variant = day === today ? 'cardTitle' : 'body';
            return (
              <View key={day} style={styles.day}>
                <AppText variant={variant}>{day === today ? `${dayName(day)} · bugün` : dayName(day)}</AppText>
                <AppText variant={variant} color={w?.isActive ? colors.text : colors.textMuted}>
                  {w?.isActive ? `${formatTime(w.startHour)} – ${formatTime(w.endHour)}` : 'Kapalı'}
                </AppText>
              </View>
            );
          })}
        </View>
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  content: { gap: spacing.xl },
  identity: { flexDirection: 'row', alignItems: 'center', gap: spacing.md, marginTop: -spacing.xl },
  identityText: { flex: 1, gap: 2 },
  status: { alignSelf: 'flex-start', paddingHorizontal: 10, paddingVertical: 4, borderRadius: radius.pill, marginTop: 6 },
  actions: { flexDirection: 'row', gap: spacing.xs },
  action: { flex: 1, minHeight: 68, borderWidth: 1, borderRadius: radius.input, alignItems: 'center', justifyContent: 'center', gap: 6 },
  team: { flexGrow: 0, marginHorizontal: -spacing.lg },
  teamContent: { gap: spacing.md, paddingHorizontal: spacing.lg },
  member: { width: 72, alignItems: 'center', gap: 6 },
  days: { paddingHorizontal: spacing.md, paddingBottom: spacing.sm, gap: spacing.xxs },
  day: { flexDirection: 'row', justifyContent: 'space-between' },
});
