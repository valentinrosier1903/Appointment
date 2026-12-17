import { Minus, Plus } from 'lucide-react-native';
import { StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';
import { formatTime } from '@/utils/format';
import { AppText, IconButton } from './ui';

/** "09:00:00" biçimindeki saati dakika kadar kaydırır (00:00–23:30 arasında kalır). */
export function shiftTime(time: string, minutes: number): string {
  const [h, m] = time.split(':').map(Number);
  const total = Math.min(Math.max(h * 60 + m + minutes, 0), 23 * 60 + 30);
  return `${String(Math.floor(total / 60)).padStart(2, '0')}:${String(total % 60).padStart(2, '0')}:00`;
}

/** − / + ile saat seçici. Değer "HH:mm:ss" biçimindedir. */
export function TimeStepper({ label, value, onChange, step = 30 }: { /** "Açılış", "Bitiş" … */ label: string; value: string; onChange: (v: string) => void; step?: number }) {
  const { colors } = useTheme();
  return (
    <View style={styles.field}>
      <AppText variant="smallStrong" color={colors.textMuted}>
        {label}
      </AppText>
      <View style={[styles.box, { backgroundColor: colors.surface, borderColor: colors.border }]}>
        <IconButton plain icon={Minus} color={colors.accent} label={`${label} saatini geri al`} onPress={() => onChange(shiftTime(value, -step))} />
        <AppText variant="cardTitle" accessibilityLabel={`${label} ${formatTime(value)}`}>
          {formatTime(value)}
        </AppText>
        <IconButton plain icon={Plus} color={colors.accent} label={`${label} saatini ileri al`} onPress={() => onChange(shiftTime(value, step))} />
      </View>
    </View>
  );
}

/** Başlangıç ve bitiş saati yan yana; dar ekranda alt alta. */
export function TimeRange({ labels, start, end, onStart, onEnd }: { labels: [string, string]; start: string; end: string; onStart: (v: string) => void; onEnd: (v: string) => void }) {
  return (
    <View style={styles.range}>
      <TimeStepper label={labels[0]} value={start} onChange={onStart} />
      <TimeStepper label={labels[1]} value={end} onChange={onEnd} />
    </View>
  );
}

const styles = StyleSheet.create({
  range: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
  field: { flexGrow: 1, flexBasis: 134, gap: spacing.xxs },
  box: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', borderWidth: 1, borderRadius: radius.input },
});
