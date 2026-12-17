import { ChevronLeft, ChevronRight } from 'lucide-react-native';
import { useState } from 'react';
import { StyleSheet, View } from 'react-native';

import { spacing, useTheme } from '@/theme';
import { addDays, monthName, toIsoDate } from '@/utils/format';
import { AppText } from './AppText';
import { DayStrip } from './DayStrip';
import { IconButton } from './IconButton';
import { Section } from './Section';

/** Haftalar arasında gezilebilen gün seçici. Haftalar bugünden başlayarak yedişer gün sayılır. */
export function WeekPicker({
  title,
  value,
  onChange,
  weeksBefore = 0,
  weeksAfter,
  isClosed,
  tone,
}: {
  /** Verilmezse başlıkta ay adı gösterilir. */
  title?: string;
  value: string;
  onChange: (iso: string) => void;
  weeksBefore?: number;
  weeksAfter: number;
  isClosed?: (d: Date) => boolean;
  tone?: 'customer' | 'business';
}) {
  const { colors } = useTheme();
  const [week, setWeek] = useState(0);
  const days = Array.from({ length: 7 }, (_, i) => {
    const d = addDays(new Date(), week * 7 + i);
    return { iso: toIsoDate(d), closed: isClosed?.(d) };
  });
  const months = [...new Set([monthName(days[0].iso), monthName(days[6].iso)])].join(' – ');

  return (
    <Section
      title={title ?? months}
      right={
        <View style={styles.weeks}>
          <IconButton plain icon={ChevronLeft} label="Önceki hafta" disabled={week <= -weeksBefore} onPress={() => setWeek((w) => w - 1)} />
          {title ? (
            <AppText variant="label" color={colors.textMuted}>
              {months}
            </AppText>
          ) : null}
          <IconButton plain icon={ChevronRight} label="Sonraki hafta" disabled={week >= weeksAfter} onPress={() => setWeek((w) => w + 1)} />
        </View>
      }>
      <DayStrip days={days} value={value} onChange={onChange} tone={tone} />
    </Section>
  );
}

const styles = StyleSheet.create({
  // 44 px'lik ikonlar başlık satırını büyütmesin.
  weeks: { flexDirection: 'row', alignItems: 'center', marginVertical: -spacing.sm, marginRight: -spacing.sm },
});
