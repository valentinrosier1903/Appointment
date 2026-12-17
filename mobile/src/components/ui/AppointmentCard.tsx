import { CalendarPlus, Navigation, X } from 'lucide-react-native';
import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Button } from './Button';
import { Card } from './Card';
import { DateBox } from './DateBox';
import { Icon, type LucideIcon } from './Icon';
import { StatusBadge, type BadgeStatus } from './StatusBadge';

const STEPS = ['Gönderildi', 'İşletme onayı', 'Randevu'];
/** Tamamlanan adım sayısı; iptal/ret gibi durumlarda çubuk yerine rozet gösterilir. */
const DONE: Partial<Record<BadgeStatus, number>> = { Pending: 1, Approved: 2, Completed: 3 };

interface AppointmentCardProps {
  /** "2026-12-16" */
  date: string;
  /** "15:30 – 16:15" */
  timeRange: string;
  businessName: string;
  /** "Saç kesimi · Elif · 450 ₺" */
  detail: string;
  status: BadgeStatus;
  onDirections?: () => void;
  onAddToCalendar?: () => void;
  onCancel?: () => void;
  /** Kartın üst kısmına dokununca (ör. işletme detayı). */
  onPress?: () => void;
  busy?: boolean;
}

/** Müşterinin yaklaşan randevusu. */
export function AppointmentCard({ date, timeRange, businessName, detail, status, onDirections, onAddToCalendar, onCancel, onPress, busy }: AppointmentCardProps) {
  const { colors } = useTheme();
  const done = DONE[status];
  const hasActions = !!(onDirections || onAddToCalendar || onCancel);
  return (
    <Card style={[styles.card, hasActions && styles.withActions]}>
      <Pressable onPress={onPress} disabled={!onPress} accessibilityRole={onPress ? 'button' : undefined} style={({ pressed }) => [styles.head, pressed && { opacity: 0.7 }]}>
        <DateBox date={date} />
        <View style={styles.body}>
          <AppText variant="section">{timeRange}</AppText>
          <AppText variant="cardTitle" numberOfLines={1}>
            {businessName}
          </AppText>
          <AppText variant="caption" color={colors.textMuted} numberOfLines={2}>
            {detail}
          </AppText>
        </View>
      </Pressable>
      {done ? <Progress done={done} /> : <StatusBadge status={status} />}
      {hasActions ? (
        <View style={[styles.actions, { borderTopColor: colors.divider }]}>
          {onDirections ? <Action icon={Navigation} label="Yol tarifi" disabled={busy} onPress={onDirections} /> : null}
          {onAddToCalendar ? <Action icon={CalendarPlus} label="Takvime" onPress={onAddToCalendar} /> : null}
          {onCancel ? <Action icon={X} label="İptal et" danger disabled={busy} onPress={onCancel} /> : null}
        </View>
      ) : null}
    </Card>
  );
}

function Progress({ done }: { done: number }) {
  const { colors } = useTheme();
  return (
    <View style={styles.steps} accessible accessibilityLabel={`Randevu durumu: ${STEPS[done - 1]} tamamlandı`}>
      {STEPS.map((label, i) => {
        // Sıradaki adım sarı: "İşletme onayı" bekleniyor.
        const waiting = i === done && done === 1;
        const bar = i < done ? colors.accent : waiting ? colors.warningBar : colors.surfaceAlt;
        const text = i < done ? colors.accent : waiting ? colors.warningText : colors.textMuted;
        return (
          <View key={label} style={styles.step}>
            <View style={[styles.bar, { backgroundColor: bar }]} />
            <AppText variant="smallStrong" color={text} numberOfLines={1}>
              {label}
            </AppText>
          </View>
        );
      })}
    </View>
  );
}

function Action({ icon, label, onPress, danger, disabled }: { icon: LucideIcon; label: string; onPress: () => void; danger?: boolean; disabled?: boolean }) {
  const { colors } = useTheme();
  const fg = danger ? colors.dangerText : colors.text;
  return (
    <Pressable onPress={onPress} disabled={disabled} accessibilityRole="button" accessibilityState={{ disabled: !!disabled }} style={({ pressed }) => [styles.action, (pressed || disabled) && { opacity: 0.5 }]}>
      <Icon icon={icon} size={18} color={fg} />
      <AppText variant="label" color={fg} numberOfLines={1}>
        {label}
      </AppText>
    </Pressable>
  );
}

/** Geçmiş sekmesindeki sade kart. */
export function PastAppointmentCard({
  date,
  businessName,
  detail,
  status,
  onRebook,
}: Pick<AppointmentCardProps, 'date' | 'businessName' | 'detail' | 'status'> & { onRebook?: () => void }) {
  const { colors } = useTheme();
  return (
    <Card style={styles.head}>
      <DateBox date={date} muted />
      <View style={styles.body}>
        <AppText variant="cardTitle" numberOfLines={1}>
          {businessName}
        </AppText>
        <AppText variant="caption" color={colors.textMuted} numberOfLines={1}>
          {detail}
        </AppText>
        <View style={styles.badge}>
          <StatusBadge status={status} />
        </View>
      </View>
      {onRebook ? <Button title="Tekrar al" size="sm" variant="secondary" onPress={onRebook} /> : null}
    </Card>
  );
}

const styles = StyleSheet.create({
  card: { gap: spacing.md },
  withActions: { paddingBottom: 0 },
  head: { flexDirection: 'row', alignItems: 'center', gap: 14 },
  body: { flex: 1 },
  badge: { marginTop: 6 },
  steps: { flexDirection: 'row', gap: 6 },
  step: { flex: 1, gap: 6 },
  bar: { height: 4, borderRadius: radius.pill },
  actions: { flexDirection: 'row', borderTopWidth: 1, marginHorizontal: -spacing.md },
  action: { flex: 1, minHeight: size.segment, flexDirection: 'row', gap: 6, alignItems: 'center', justifyContent: 'center' },
});
