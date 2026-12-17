import { Pressable, StyleSheet, Switch, View } from 'react-native';

import { size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

/** ListGroup içinde aç/kapa satırı. Satırın tamamı dokunulabilir. */
export function SwitchRow({ title, subtitle, value, onChange }: { title: string; subtitle?: string; value: boolean; onChange: (value: boolean) => void }) {
  const { colors, scheme } = useTheme();
  const off = scheme === 'dark' ? colors.textMuted : colors.surface;
  // react-native-web açık durumdaki düğme rengini ayrı bir prop'tan okur.
  const web = { activeThumbColor: colors.onAccent };
  return (
    <Pressable
      onPress={() => onChange(!value)}
      accessibilityRole="switch"
      accessibilityLabel={title}
      accessibilityState={{ checked: value }}
      style={({ pressed }) => [styles.row, pressed && { backgroundColor: colors.surfaceAlt }]}>
      <View style={styles.text}>
        <AppText variant="cardTitle">{title}</AppText>
        {subtitle ? (
          <AppText variant="caption" color={colors.textMuted}>
            {subtitle}
          </AppText>
        ) : null}
      </View>
      {/* Yalnızca gösterim: dokunuşu ve ekran okuyucuyu satır üstlenir. */}
      <View pointerEvents="none" aria-hidden importantForAccessibility="no-hide-descendants">
        <Switch
          {...web}
          value={value}
          trackColor={{ true: colors.accent, false: colors.border }}
          ios_backgroundColor={colors.border}
          thumbColor={value ? colors.onAccent : off}
        />
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  row: { minHeight: size.input, flexDirection: 'row', alignItems: 'center', gap: spacing.sm, paddingHorizontal: spacing.md, paddingVertical: 10 },
  text: { flex: 1 },
});
