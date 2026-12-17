import { Pressable, StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { DateBox } from './DateBox';
import { StatusBadge, type BadgeStatus } from './StatusBadge';

export function NextAppointmentCard({
  date,
  businessName,
  detail,
  status,
  onPress,
}: {
  /** "2026-12-16" */
  date: string;
  businessName: string;
  /** "15:30 · Saç kesimi · Elif" */
  detail: string;
  status: BadgeStatus;
  onPress: () => void;
}) {
  const { colors } = useTheme();
  return (
    <Pressable onPress={onPress} accessibilityRole="button" style={({ pressed }) => [styles.card, { backgroundColor: colors.inverse }, pressed && { opacity: 0.85 }]}>
      <DateBox date={date} onInverse />
      <View style={styles.body}>
        <View style={styles.top}>
          <AppText variant="smallStrong" color={colors.onInverseMuted} numberOfLines={1} style={styles.shrink}>
            Sıradaki randevun
          </AppText>
          <StatusBadge status={status} />
        </View>
        <AppText variant="button" color={colors.onInverse} numberOfLines={1}>
          {businessName}
        </AppText>
        <AppText variant="caption" color={colors.onInverseMuted} numberOfLines={1}>
          {detail}
        </AppText>
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: { flexDirection: 'row', alignItems: 'center', gap: 14, padding: spacing.md, borderRadius: radius.card },
  body: { flex: 1, gap: 2 },
  top: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.xs },
  shrink: { flexShrink: 1 },
});
