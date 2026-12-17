import { Pressable, type PressableProps } from 'react-native';

import { useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

/** Accent renkli metin aksiyonu. Görünen yükseklik 20, dokunma alanı 44 px. */
export function TextLink({ title, icon, color, ...props }: Omit<PressableProps, 'children' | 'style'> & { title: string; icon?: LucideIcon; color?: string }) {
  const { colors } = useTheme();
  const fg = color ?? colors.accent;
  return (
    <Pressable
      accessibilityRole="button"
      hitSlop={{ top: 12, bottom: 12, left: 8, right: 8 }}
      {...props}
      style={({ pressed }) => [{ flexDirection: 'row', alignItems: 'center', gap: 4 }, pressed && { opacity: 0.6 }]}>
      {icon ? <Icon icon={icon} size={16} color={fg} /> : null}
      <AppText variant="buttonSm" color={fg}>
        {title}
      </AppText>
    </Pressable>
  );
}
