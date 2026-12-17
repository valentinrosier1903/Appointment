import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

const COLUMNS = 4;

export function TimeSlotGrid({
  slots,
  value,
  onChange,
  title = 'Saat',
  hint,
}: {
  /** time: "15:30" */
  slots: { time: string; taken?: boolean }[];
  value: string | null;
  onChange: (time: string) => void;
  title?: string;
  hint?: string;
}) {
  const { colors } = useTheme();
  const rows = Array.from({ length: Math.ceil(slots.length / COLUMNS) }, (_, i) => slots.slice(i * COLUMNS, (i + 1) * COLUMNS));
  return (
    <View style={styles.grid}>
      <View style={styles.header}>
        <AppText variant="section">{title}</AppText>
        {hint ? (
          <AppText variant="caption" color={colors.textMuted} numberOfLines={1} style={styles.hint}>
            {hint}
          </AppText>
        ) : null}
      </View>
      {rows.map((row) => (
        <View key={row[0].time} style={styles.row}>
          {row.map(({ time, taken }) => {
            const selected = time === value && !taken;
            return (
              <Pressable
                key={time}
                onPress={() => onChange(time)}
                disabled={taken}
                accessibilityRole="button"
                accessibilityLabel={taken ? `${time}, dolu` : time}
                accessibilityState={{ selected, disabled: !!taken }}
                style={({ pressed }) => [
                  styles.slot,
                  { backgroundColor: colors.surface, borderColor: colors.border },
                  selected && { backgroundColor: colors.accent, borderColor: colors.accent },
                  taken && { backgroundColor: colors.neutralBg, borderColor: colors.neutralBg },
                  pressed && { opacity: 0.7 },
                ]}>
                <AppText
                  variant={selected ? 'buttonSm' : 'segment'}
                  color={selected ? colors.onAccent : taken ? colors.disabledText : colors.text}
                  style={taken && styles.strike}>
                  {time}
                </AppText>
              </Pressable>
            );
          })}
          {/* Eksik son satırda kutular genişlemesin. */}
          {Array.from({ length: COLUMNS - row.length }, (_, i) => (
            <View key={i} style={styles.filler} />
          ))}
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  grid: { gap: spacing.xs },
  header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: spacing.sm, marginBottom: spacing.xxs },
  hint: { flexShrink: 1 },
  row: { flexDirection: 'row', gap: spacing.xs },
  slot: { flex: 1, height: size.iconButton, borderRadius: radius.md, borderWidth: 1, alignItems: 'center', justifyContent: 'center' },
  filler: { flex: 1 },
  strike: { textDecorationLine: 'line-through' },
});
