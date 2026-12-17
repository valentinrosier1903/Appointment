import type { LucideIcon } from 'lucide-react-native';

import { size as sizes, useTheme } from '@/theme';

export type { LucideIcon };

export function Icon({
  icon: Glyph,
  size = sizes.icon,
  color,
  strokeWidth = 1.8,
  fill = 'none',
}: {
  icon: LucideIcon;
  size?: number;
  color?: string;
  strokeWidth?: number;
  fill?: string;
}) {
  const { colors } = useTheme();
  return <Glyph size={size} color={color ?? colors.text} strokeWidth={strokeWidth} fill={fill} />;
}
