import { Text, type TextProps } from 'react-native';

import { type, useTheme, type TypeVariant } from '@/theme';

/** Tüm metinlerin temeli: boyut ve ağırlık `type` token'larından gelir. */
export function AppText({ variant = 'body', color, style, ...props }: TextProps & { variant?: TypeVariant; color?: string }) {
  const { colors } = useTheme();
  return <Text {...props} style={[type[variant], { color: color ?? colors.text }, style]} />;
}
