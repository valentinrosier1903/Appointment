import type { ReactNode } from 'react';
import { StyleSheet, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';

import { size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

/** Screen'in `footer` alanında kullanılır. Özet verilmezse buton tam genişlikte durur. */
export function BottomActionBar({ summary, price, children }: { summary?: string; price?: string; children: ReactNode }) {
  const { colors } = useTheme();
  const insets = useSafeAreaInsets();
  const hasInfo = !!(summary || price);
  return (
    <View style={[styles.bar, { backgroundColor: colors.surface, borderTopColor: colors.border, paddingBottom: Math.max(28, insets.bottom + spacing.xs) }]}>
      <View style={styles.inner}>
        {hasInfo ? (
          <View style={styles.info}>
            {summary ? (
              <AppText variant="caption" color={colors.textMuted} numberOfLines={1}>
                {summary}
              </AppText>
            ) : null}
            {price ? <AppText variant="price">{price}</AppText> : null}
          </View>
        ) : null}
        <View style={hasInfo ? styles.action : styles.full}>{children}</View>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  bar: { borderTopWidth: 1, paddingTop: 14, paddingHorizontal: spacing.lg },
  inner: { width: '100%', maxWidth: size.maxContent, alignSelf: 'center', flexDirection: 'row', alignItems: 'center', gap: spacing.md },
  info: { flex: 1 },
  action: { minWidth: 140 },
  full: { flex: 1 },
});
