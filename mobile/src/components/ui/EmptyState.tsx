import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';

export function EmptyState({ message, actionLabel, onAction }: { message: string; actionLabel?: string; onAction?: () => void }) {
  const { colors } = useTheme();
  return (
    <View style={[styles.box, { borderColor: colors.border }]}>
      <AppText variant="caption" color={colors.textMuted} style={styles.message}>
        {message}
      </AppText>
      {actionLabel && onAction ? (
        <Pressable onPress={onAction} accessibilityRole="button" style={({ pressed }) => [styles.action, pressed && { opacity: 0.6 }]}>
          <AppText variant="buttonSm" color={colors.accent}>
            {actionLabel}
          </AppText>
        </Pressable>
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  box: {
    minHeight: 68,
    borderWidth: 1,
    borderStyle: 'dashed',
    borderRadius: radius.card,
    paddingHorizontal: spacing.md,
    paddingVertical: spacing.xs,
    flexDirection: 'row',
    alignItems: 'center',
    gap: spacing.sm,
  },
  message: { flex: 1 },
  action: { minHeight: size.iconButton, maxWidth: '50%', justifyContent: 'center' },
});
