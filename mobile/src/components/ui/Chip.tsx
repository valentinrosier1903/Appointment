import { Check } from 'lucide-react-native';
import { useRef, type ReactNode } from 'react';
import { Pressable, ScrollView, StyleSheet } from 'react-native';

import { useDragScroll } from '@/hooks/use-drag-scroll';
import { radius, size, spacing, useTheme } from '@/theme';
import { AppText } from './AppText';
import { Icon, type LucideIcon } from './Icon';

export function Chip({
  label,
  selected = false,
  onPress,
  soft,
  showCheck,
  icon,
  leading,
  disabled,
}: {
  label: string;
  selected?: boolean;
  onPress: () => void;
  /** Seçiliyken dolu zemin yerine yumuşak zemin + accent çerçeve (ör. çalışan seçimi). */
  soft?: boolean;
  showCheck?: boolean;
  icon?: LucideIcon;
  /** Metinden önce gelen öğe (ör. küçük Avatar). */
  leading?: ReactNode;
  disabled?: boolean;
}) {
  const { colors } = useTheme();
  let look = { bg: colors.surface, fg: colors.text, border: colors.border };
  if (disabled) look = { bg: colors.disabledBg, fg: colors.disabledText, border: colors.disabledBg };
  else if (selected && soft) look = { bg: colors.accentSoft, fg: colors.accentSoftText, border: colors.accent };
  else if (selected) look = { bg: colors.accent, fg: colors.onAccent, border: colors.accent };
  return (
    <Pressable
      onPress={onPress}
      disabled={disabled}
      hitSlop={{ top: 2, bottom: 2 }}
      accessibilityRole="button"
      accessibilityLabel={label}
      accessibilityState={{ selected, disabled: !!disabled }}
      style={({ pressed }) => [
        styles.chip,
        { backgroundColor: look.bg, borderColor: look.border, borderWidth: selected && soft ? 1.5 : 1 },
        pressed && { opacity: 0.7 },
      ]}>
      {leading}
      {selected && showCheck ? <Icon icon={Check} size={16} color={look.fg} strokeWidth={2.4} /> : icon ? <Icon icon={icon} size={16} color={look.fg} /> : null}
      <AppText variant={selected ? 'buttonSm' : 'segment'} color={look.fg} numberOfLines={1}>
        {label}
      </AppText>
    </Pressable>
  );
}

/** Yatay kaydırılan chip satırı; ekran kenar boşluğunun dışına taşarak kayar. */
export function ChipScroller({ children }: { children: ReactNode }) {
  const ref = useRef(null);
  useDragScroll(ref);
  return (
    <ScrollView ref={ref} horizontal showsHorizontalScrollIndicator={false} style={styles.scroller} contentContainerStyle={styles.scrollerContent}>
      {children}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  chip: { height: size.chip, borderRadius: radius.pill, paddingHorizontal: 14, flexDirection: 'row', alignItems: 'center', gap: 6 },
  scroller: { flexGrow: 0, marginHorizontal: -spacing.lg },
  scrollerContent: { gap: spacing.xs, paddingHorizontal: spacing.lg, paddingVertical: 2 },
});
