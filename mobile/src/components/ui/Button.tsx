import { ActivityIndicator, Pressable, StyleSheet, type StyleProp, type ViewStyle } from 'react-native';

import { radius, size as sizes, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

export type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'dark' | 'ghost';

export function Button({
  title,
  onPress,
  variant = 'primary',
  size = 'md',
  icon,
  loading,
  disabled,
  style,
}: {
  title: string;
  onPress: () => void;
  variant?: ButtonVariant;
  size?: 'md' | 'sm';
  icon?: LucideIcon;
  loading?: boolean;
  disabled?: boolean;
  style?: StyleProp<ViewStyle>;
}) {
  const { colors } = useTheme();
  const look: Record<ButtonVariant, { bg: string; fg: string; border?: string }> = {
    primary: { bg: colors.accent, fg: colors.onAccent },
    secondary: { bg: colors.surface, fg: colors.text, border: colors.border },
    danger: { bg: colors.dangerBg, fg: colors.dangerText, border: colors.dangerBorder },
    dark: { bg: colors.inverse, fg: colors.onInverse },
    ghost: { bg: 'transparent', fg: colors.accent },
  };
  const off = disabled && !loading;
  const v = off ? { bg: variant === 'ghost' ? 'transparent' : colors.disabledBg, fg: colors.disabledText, border: undefined } : look[variant];
  return (
    <Pressable
      onPress={onPress}
      disabled={disabled || loading}
      accessibilityRole="button"
      accessibilityLabel={title}
      accessibilityState={{ disabled: !!(disabled || loading), busy: !!loading }}
      style={({ pressed }) => [
        styles.base,
        size === 'sm' && styles.sm,
        { backgroundColor: pressed && variant === 'primary' ? colors.accentPressed : v.bg, borderColor: v.border ?? 'transparent' },
        pressed && variant !== 'primary' && { opacity: 0.7 },
        style,
      ]}>
      {loading ? (
        <ActivityIndicator color={v.fg} />
      ) : (
        <>
          {icon ? <Icon icon={icon} color={v.fg} size={size === 'sm' ? 18 : sizes.icon} /> : null}
          <AppText variant={size === 'sm' ? 'buttonSm' : 'button'} color={v.fg} numberOfLines={1} style={styles.label}>
            {title}
          </AppText>
        </>
      )}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  base: {
    minHeight: sizes.button,
    borderRadius: radius.input,
    borderWidth: 1,
    paddingHorizontal: spacing.lg,
    flexDirection: 'row',
    gap: spacing.xs,
    alignItems: 'center',
    justifyContent: 'center',
  },
  sm: { minHeight: sizes.buttonSm, paddingHorizontal: spacing.sm },
  label: { flexShrink: 1 },
});
