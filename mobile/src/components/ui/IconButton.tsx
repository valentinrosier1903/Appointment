import { Pressable, StyleSheet, View } from 'react-native';

import { radius, size, useTheme } from '@/theme';
import { Icon, type LucideIcon } from './Icon';

export interface IconButtonProps {
  icon: LucideIcon;
  /** Ekran okuyucu etiketi; ikon tek başına anlam taşımadığı için zorunlu. */
  label: string;
  onPress: () => void;
  color?: string;
  /** Dolu ikon (ör. seçili favori kalbi). */
  filled?: boolean;
  /** Okunmamış bildirim noktası. */
  dot?: boolean;
  /** Çerçevesiz: kart ve form içindeki ikonlar. */
  plain?: boolean;
  disabled?: boolean;
}

export function IconButton({ icon, label, onPress, color, filled, dot, plain, disabled }: IconButtonProps) {
  const { colors } = useTheme();
  const tint = disabled ? colors.disabledText : (color ?? colors.text);
  return (
    <Pressable
      onPress={onPress}
      disabled={disabled}
      accessibilityRole="button"
      accessibilityLabel={label}
      accessibilityState={{ disabled: !!disabled }}
      style={({ pressed }) => [
        styles.box,
        !plain && { backgroundColor: colors.surface, borderColor: colors.border, borderWidth: 1 },
        pressed && { opacity: 0.7 },
      ]}>
      <Icon icon={icon} color={tint} fill={filled ? tint : 'none'} />
      {dot ? <View style={[styles.dot, { backgroundColor: colors.warningText, borderColor: colors.surface }]} /> : null}
    </Pressable>
  );
}

const styles = StyleSheet.create({
  box: { width: size.iconButton, height: size.iconButton, borderRadius: radius.input, alignItems: 'center', justifyContent: 'center' },
  dot: { position: 'absolute', top: 9, right: 9, width: 10, height: 10, borderRadius: radius.pill, borderWidth: 2 },
});
