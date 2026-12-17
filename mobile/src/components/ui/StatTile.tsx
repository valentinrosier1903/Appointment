import { StyleSheet, View } from 'react-native';

import { radius, spacing, type, useTheme } from '@/theme';
import { AppText } from './AppText';

/** İşletme özet kutusu; yan yana dizildiğinde eşit genişlikte durur. */
export function StatTile({ label, value, tone = 'default' }: { label: string; value: string; tone?: 'default' | 'warning' | 'accent' }) {
  const { colors } = useTheme();
  const warning = tone === 'warning';
  return (
    <View
      accessible
      accessibilityLabel={`${label}: ${value}`}
      style={[
        styles.tile,
        warning
          ? { backgroundColor: colors.warningBg, borderColor: colors.warningBorder ?? colors.warningBg }
          : { backgroundColor: colors.surface, borderColor: colors.border },
      ]}>
      <AppText variant="smallStrong" color={warning ? colors.warningText : colors.textMuted} numberOfLines={1}>
        {label}
      </AppText>
      {/* Dar ekranda uzun tutar ("12.450 ₺") kesilmesin; web adjustsFontSizeToFit desteklemiyor. */}
      <AppText variant={value.length > 6 ? 'section' : 'stat'} color={warning ? colors.warningText : tone === 'accent' ? colors.accent : colors.text} numberOfLines={1} adjustsFontSizeToFit style={styles.value}>
        {value}
      </AppText>
    </View>
  );
}

const styles = StyleSheet.create({
  tile: { flex: 1, borderWidth: 1, borderRadius: radius.input, padding: spacing.sm, gap: spacing.xxs },
  // İki boyut yan yana gelince kutular aynı hizada kalsın.
  value: { lineHeight: type.stat.lineHeight },
});
