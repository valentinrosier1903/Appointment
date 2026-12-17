import { Pressable, StyleSheet } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

/** Liste sonundaki kesikli "yeni ekle" butonu. */
export function DashedButton({ icon, title, onPress }: { icon: LucideIcon; title: string; onPress: () => void }) {
  const { colors } = useTheme();
  return (
    <Pressable onPress={onPress} accessibilityRole="button" style={({ pressed }) => [styles.base, { borderColor: colors.placeholder }, pressed && { opacity: 0.6 }]}>
      <Icon icon={icon} color={colors.accent} />
      <AppText variant="cardTitle" color={colors.accent}>
        {title}
      </AppText>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  base: {
    minHeight: size.button,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    gap: spacing.xs,
    borderWidth: 1,
    borderStyle: 'dashed',
    borderRadius: radius.card,
  },
});
