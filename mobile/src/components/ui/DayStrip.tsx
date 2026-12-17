import { Pressable, StyleSheet, View } from 'react-native';

import { radius, useTheme } from '@/theme';
import { dayShort, formatDateLong, parseIsoDate } from '@/utils/format';
import { AppText } from './AppText';

/** Yedi günlük seçici. */
export function DayStrip({
  days,
  value,
  onChange,
  tone = 'customer',
}: {
  /** iso: "2026-12-16" */
  days: { iso: string; closed?: boolean }[];
  value: string;
  onChange: (iso: string) => void;
  tone?: 'customer' | 'business';
}) {
  const { colors } = useTheme();
  const active = tone === 'business' ? { bg: colors.accent, fg: colors.onAccent } : { bg: colors.inverse, fg: colors.onInverse };
  return (
    <View style={styles.row}>
      {days.map(({ iso, closed }) => {
        const d = parseIsoDate(iso);
        const selected = iso === value && !closed;
        const strike = closed ? styles.strike : undefined;
        return (
          <Pressable
            key={iso}
            onPress={() => onChange(iso)}
            disabled={closed}
            accessibilityRole="button"
            accessibilityLabel={closed ? `${formatDateLong(iso)}, kapalı` : formatDateLong(iso)}
            accessibilityState={{ selected, disabled: !!closed }}
            style={({ pressed }) => [
              styles.day,
              { backgroundColor: colors.surface, borderColor: colors.border },
              selected && { backgroundColor: active.bg, borderColor: active.bg },
              closed && styles.closed,
              pressed && { opacity: 0.7 },
            ]}>
            <AppText variant="smallStrong" color={selected ? active.fg : colors.textMuted} style={strike}>
              {dayShort(d)}
            </AppText>
            <AppText variant="section" color={selected ? active.fg : closed ? colors.disabledText : colors.text} style={strike}>
              {d.getDate()}
            </AppText>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', gap: 6 },
  day: { flex: 1, height: 62, borderRadius: radius.input, borderWidth: 1, alignItems: 'center', justifyContent: 'center', gap: 2 },
  closed: { borderStyle: 'dashed', backgroundColor: 'transparent' },
  strike: { textDecorationLine: 'line-through' },
});
