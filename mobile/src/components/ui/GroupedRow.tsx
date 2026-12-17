import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';

import { radius, spacing, useTheme } from '@/theme';

/** ListGroup görünümünün FlatList karşılığı: uzun listelerde satırlar tek kart gibi durur. */
export function GroupedRow({ first, last, children }: { first: boolean; last: boolean; children: ReactNode }) {
  const { colors } = useTheme();
  return (
    <View style={[styles.row, { backgroundColor: colors.surface, borderColor: colors.border }, first && styles.first, last && styles.last]}>
      {first ? null : <View style={[styles.divider, { backgroundColor: colors.divider }]} />}
      {children}
    </View>
  );
}

const styles = StyleSheet.create({
  row: { borderLeftWidth: 1, borderRightWidth: 1, overflow: 'hidden' },
  first: { borderTopWidth: 1, borderTopLeftRadius: radius.card, borderTopRightRadius: radius.card },
  last: { borderBottomWidth: 1, borderBottomLeftRadius: radius.card, borderBottomRightRadius: radius.card },
  divider: { height: 1, marginHorizontal: spacing.md },
});
