import { Pressable, StyleSheet } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

/** Kart içindeki ikincil, accentSoft zeminli küçük aksiyon (ör. "Aynısı"). */
export function SoftButton({ title, label, onPress }: { title: string; label?: string; onPress: () => void }) {
  const { colors } = useTheme();
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={label ?? title} style={({ pressed }) => [styles.base, { backgroundColor: colors.accentSoft }, pressed && { opacity: 0.7 }]}>
      <AppText variant="buttonSm" color={colors.accentSoftText}>
        {title}
      </AppText>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  base: { minHeight: size.buttonSm, borderRadius: radius.input, paddingHorizontal: spacing.md, alignItems: 'center', justifyContent: 'center' },
});
