import { Check, Phone } from 'lucide-react-native';
import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Button } from './Button';
import { Card } from './Card';
import { IconButton } from './IconButton';
import { StatusBadge, type BadgeStatus } from './StatusBadge';

interface TimelineAction {
  title: string;
  onPress: () => void;
}

/** İşletme takvimindeki randevu satırı. */
export function TimelineItem({
  start,
  end,
  title,
  detail,
  status,
  note,
  onCall,
  decline,
  accept,
  busy,
}: {
  start: string;
  end: string;
  /** "Ayşe Yılmaz · Saç kesimi" */
  title: string;
  /** "Elif · 450 ₺" */
  detail: string;
  status: BadgeStatus;
  /** Müşterinin notu */
  note?: string;
  onCall?: () => void;
  /** Olumsuz aksiyon: "Reddet" / "İptal et" */
  decline?: TimelineAction;
  /** Olumlu aksiyon: "Onayla" / "Tamamla" */
  accept?: TimelineAction;
  busy?: boolean;
}) {
  const { colors } = useTheme();
  const cancelled = status === 'Cancelled' || status === 'Rejected';
  const strike = cancelled && styles.strike;
  const main = cancelled ? colors.textMuted : colors.text;
  return (
    <View style={styles.row}>
      <View style={styles.time}>
        <AppText variant="buttonSm" color={main} style={strike}>
          {start}
        </AppText>
        <AppText variant="small" color={colors.textMuted} style={strike}>
          {end}
        </AppText>
      </View>
      <Card style={styles.card}>
        <View style={styles.head}>
          <View style={styles.text}>
            <AppText variant="cardTitle" color={main} style={strike}>
              {title}
            </AppText>
            <AppText variant="caption" color={colors.textMuted} style={strike}>
              {detail}
            </AppText>
          </View>
          <StatusBadge status={status} />
        </View>
        {note ? (
          <AppText variant="caption" color={colors.textSecondary}>{`Not: ${note}`}</AppText>
        ) : null}
        {onCall || decline || accept ? (
          <View style={styles.actions}>
            {onCall ? <IconButton icon={Phone} label="Müşteriyi ara" onPress={onCall} disabled={busy} /> : null}
            {decline ? (
              <Pressable
                onPress={decline.onPress}
                disabled={busy}
                accessibilityRole="button"
                style={({ pressed }) => [styles.reject, { borderColor: colors.dangerText }, (pressed || busy) && { opacity: 0.6 }]}>
                <AppText variant="buttonSm" color={colors.dangerText}>
                  {decline.title}
                </AppText>
              </Pressable>
            ) : null}
            {accept ? <Button title={accept.title} size="sm" icon={Check} onPress={accept.onPress} loading={busy} style={styles.approve} /> : null}
          </View>
        ) : null}
      </Card>
    </View>
  );
}

/** Randevular arasındaki boş zaman. */
export function TimelineGap({ start, end }: { start: string; end: string }) {
  const { colors } = useTheme();
  return (
    <View style={styles.row}>
      <View style={styles.time} />
      <View style={[styles.gap, { borderColor: colors.border }]}>
        <AppText variant="caption" color={colors.textMuted}>{`Boş · ${start} – ${end}`}</AppText>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', gap: spacing.sm },
  time: { width: 44, paddingTop: 14 },
  card: { flex: 1, padding: 14, gap: spacing.sm },
  head: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing.xs },
  text: { flex: 1, gap: 2 },
  strike: { textDecorationLine: 'line-through' },
  // Genişlikler metne göre; dar ekranda alt satıra iner.
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.xs },
  reject: { flexGrow: 1, paddingHorizontal: spacing.xs, minHeight: size.buttonSm, borderWidth: 1, borderRadius: radius.input, alignItems: 'center', justifyContent: 'center' },
  approve: { flexGrow: 2 },
  gap: { flex: 1, minHeight: size.iconButton, borderWidth: 1, borderStyle: 'dashed', borderRadius: radius.input, justifyContent: 'center', paddingHorizontal: 14 },
});
